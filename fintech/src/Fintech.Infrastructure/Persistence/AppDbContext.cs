using Fintech.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fintech.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Account> Accounts => Set<Account>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // modelBuilder.Entity<Account>().HasKey(x => x.Id);
            modelBuilder.Entity<Account>(b =>
            {
                b.ToTable("accounts");
                b.HasKey("Id");
                b.Property(x => x.OwnerName).IsRequired();
                b.Property(x => x.Balance).IsRequired();
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
