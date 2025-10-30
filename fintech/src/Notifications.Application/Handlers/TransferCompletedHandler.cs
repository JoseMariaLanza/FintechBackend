using Fintech.Shared.Events;
using Notifications.Application.Abstractions;
using Notifications.Application.Entities;
using System.Text.Json;

namespace Notifications.Application.Handlers
{
    public sealed class TransferCompletedHandler
    {
        private readonly INotificationsDb _db;
        public TransferCompletedHandler(INotificationsDb db) => _db = db;

        public async Task HandleAsync(TransferCompleted evt, CancellationToken ct)
        {
            if (await _db.ExistsByTransferIdAsync(evt.TransferId, ct)) return;

            await _db.AddAsync(new Notification
            {
                Type = nameof(TransferCompleted),
                Payload = JsonSerializer.Serialize(evt)
            }, ct);

            await _db.SaveChangesAsync();
        }
    }
}
