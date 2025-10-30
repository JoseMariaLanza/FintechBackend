using Microsoft.EntityFrameworkCore;
using Notifications.Application.Persistence;
using Testcontainers.PostgreSql;

namespace Fintech.IntegrationTests.Infra
{
    public sealed class PostgresFixture : IAsyncLifetime
    {
        public PostgreSqlContainer Container { get; } =
            new PostgreSqlBuilder()
                .WithImage("postgres:16-alpine")
                .WithUsername("postgres").WithPassword("password")
                .WithDatabase("postgres")
            .Build();

        public string ConnectionString => Container.GetConnectionString();

        public async Task InitializeAsync()
        {
            await Container.StartAsync();
            var opts = new DbContextOptionsBuilder<NotificationsDb>()
                .UseNpgsql(ConnectionString).Options;
            using var db = new NotificationsDb(opts);
            await db.Database.MigrateAsync();
        }

        public Task DisposeAsync() => Container.DisposeAsync().AsTask();
    }
}
