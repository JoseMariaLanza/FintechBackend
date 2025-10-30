using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Notifications.Application.Abstractions;
using Notifications.Application.Entities;

namespace Notifications.Application.Persistence
{
    public sealed class NotificationsDb : DbContext, INotificationsDb
    {
        public NotificationsDb(DbContextOptions<NotificationsDb> options) : base(options) { }
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Notification>(b =>
            {
                b.ToTable("notifications");
                b.HasKey(x => x.Id);
                b.Property(x => x.Type).IsRequired();
                b.Property(x => x.Payload).IsRequired();
                b.Property(x => x.CreatedAt).IsRequired();
            });
        }

        public Task<bool> ExistsByTransferIdAsync(Guid transferId, CancellationToken ct = default)
            => Notifications.AnyAsync(n => n.Payload.Contains(transferId.ToString()), ct);

        public Task AddAsync(Notification notification, CancellationToken ct = default)
            { Notifications.Add(notification); return Task.CompletedTask; }

        public override Task<int> SaveChangesAsync(CancellationToken ct = default) => base.SaveChangesAsync(ct);
    }
}
