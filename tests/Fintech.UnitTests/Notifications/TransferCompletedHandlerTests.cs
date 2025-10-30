using Fintech.Shared.Events;
using FluentAssertions;
using Notifications.Application.Abstractions;
using Notifications.Application.Entities;
using Notifications.Application.Handlers;
using System.Collections.Concurrent;

namespace Fintech.UnitTests.Notifications
{
    sealed class FakeNotificationsDb : INotificationsDb
    {
        private readonly ConcurrentBag<Notification> _store = new();

        public Task<bool> ExistsByTransferIdAsync(Guid id, CancellationToken ct = default)
            => Task.FromResult(_store.Any(n => n.Payload.Contains(id.ToString())));

        public Task AddAsync(Notification notification, CancellationToken ct = default)
        { _store.Add(notification); return Task.CompletedTask; }

        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(1);

        public int Count => _store.Count;
    }

    public class TransferCompletedHandlerTests
    {
        [Fact]
        public async Task Should_persist_notification_on_event_without_EF()
        {
            var fake = new FakeNotificationsDb();
            var handler = new TransferCompletedHandler(fake);

            var evt = new TransferCompleted(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 150m, DateTime.UtcNow);

            await handler.HandleAsync(evt, CancellationToken.None);

            fake.Count.Should().Be(1);
        }
    }
}
