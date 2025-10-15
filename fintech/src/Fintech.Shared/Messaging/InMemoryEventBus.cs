using System.Collections.Concurrent;

namespace Fintech.Shared.Messaging
{
    public sealed class InMemoryEventBus : IEventBus
    {
        // Solo para tests: “bandeja” por tipo de evento
        private static readonly ConcurrentDictionary<Type, List<object>> _events = new();

        public Task PublishAsync<T>(T @event, string? routingKey = null, CancellationToken ct = default)
        {
            var list = _events.GetOrAdd(typeof(T), _ => new List<object>());
            list.Add(@event!);
            return Task.CompletedTask;
        }

        // Helpers para tests
        public static IReadOnlyList<T> Drain<T>()
        {
            if (_events.TryGetValue(typeof(T), out var list))
            {
                var typed = list.Cast<T>().ToList();
                list.Clear();
                return typed;
            }
            return Array.Empty<T>();
        }

        public static void ClearAll() => _events.Clear();
    }
}
