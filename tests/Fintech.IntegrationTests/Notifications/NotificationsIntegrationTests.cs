using Fintech.IntegrationTests.Infra;
using Fintech.Shared.Events;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Notifications.Application.Handlers;
using Notifications.Application.Persistence;

namespace Fintech.IntegrationTests.Notifications
{
    public class NotificationsIntegrationTests : IClassFixture<PostgresNotificationsFixture>
    {
        private readonly string _cs;
        public NotificationsIntegrationTests(PostgresNotificationsFixture fx) => _cs = fx.ConnectionString;

        [Fact]
        public async Task TransferCompletedHandler_persists_in_Postgres()
        {
            var opts = new DbContextOptionsBuilder<NotificationsDb>().UseNpgsql(_cs).Options;
            await using var db = new NotificationsDb(opts);

            var handler = new TransferCompletedHandler(db);
            var evt = new TransferCompleted(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 99m, DateTime.UtcNow);
            await handler.HandleAsync(evt, CancellationToken.None);

            var count = await db.Notifications.CountAsync(n => n.Payload.Contains(evt.TransferId.ToString()));
            count.Should().Be(1);
        }
    }
}
