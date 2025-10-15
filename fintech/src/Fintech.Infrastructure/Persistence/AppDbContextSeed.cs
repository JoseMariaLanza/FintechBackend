using Fintech.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintech.Infrastructure.Persistence
{
    public static class AppDbContextSeed
    {
        public static async Task SeedAsync(AppDbContext db, CancellationToken ct)
        {
            // Idempotente: Sólo si no hay cuentas
            if (!await db.Accounts.AnyAsync(ct))
            {
                db.Accounts.AddRange(
                    new Account(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Alice", 1000),
                    new Account(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Bob", 500)
                );
                await db.SaveChangesAsync(ct);
            }
        }
    }
}
