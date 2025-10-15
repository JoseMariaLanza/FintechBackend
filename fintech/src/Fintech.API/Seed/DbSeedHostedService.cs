using Fintech.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Fintech.API.Seed
{
    public sealed class DbSeedHostedService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHostEnvironment _environment;

        public DbSeedHostedService(IServiceProvider serviceProvider, IHostEnvironment environment)
        {
            _serviceProvider = serviceProvider;
            _environment = environment;
        }

        public async Task StartAsync(CancellationToken ct)
        {
            // Solo en Development
            if (!_environment.IsDevelopment()) return;

            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Aplica migraciones pendientes y hace seed
            await db.Database.MigrateAsync(ct);
            await AppDbContextSeed.SeedAsync(db, ct);
        }

        public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
