using Fintech.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Fintech.IntegrationTests.Infra
{
    public sealed class PostgresAppFixture : IAsyncLifetime
    {
        public PostgreSqlContainer Container { get; } = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithDatabase("test_app")
            .Build();

        public string ConnectionsString => Container.GetConnectionString();

        public async Task InitializeAsync()
        {
            await Container.StartAsync();

            var opts = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(ConnectionsString)
                .Options;

            await using var db = new AppDbContext(opts);
            await db.Database.MigrateAsync();
        }

        public Task DisposeAsync() => Container.DisposeAsync().AsTask();
    }
}
