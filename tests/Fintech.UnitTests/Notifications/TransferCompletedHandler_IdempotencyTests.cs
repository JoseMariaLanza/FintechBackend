using Fintech.Shared.Events;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Notifications.Application.Handlers;
using Notifications.Application.Persistence;

namespace Fintech.UnitTests.Notifications
{
    public class TransferCompletedHandler_IdempotencyTests
    {
        [Fact]
        public async Task Handling_same_event_twice_should_persist_only_once()
        {
            var opts = new DbContextOptionsBuilder<NotificationsDb>()
                .UseInMemoryDatabase("notif-idem")
                .Options;

            await using var db = new NotificationsDb(opts);
            var handler = new TransferCompletedHandler(db);

            var evt = new TransferCompleted(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 50m, DateTime.UtcNow);

            await handler.HandleAsync(evt, CancellationToken.None);
            await handler.HandleAsync(evt, CancellationToken.None);

            var count = await db.Notifications.CountAsync(n => n.Payload.Contains(evt.TransferId.ToString()));
            count.Should().Be(1);
        }
    }
}
