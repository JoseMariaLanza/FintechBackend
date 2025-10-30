using Fintech.Application.Common.Interfaces;
using Fintech.Domain.Entities;
using Fintech.Infrastructure.Persistence;

namespace Fintech.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDbContext _appDbContext;
        public AccountRepository(AppDbContext db) => _appDbContext = db;

        public Task<Account?> GetByIdAsync(Guid id) => _appDbContext.Accounts.FindAsync(id).AsTask();
        public Task AddAsync(Account account) => _appDbContext.Accounts.AddAsync(account).AsTask();
        public Task<int> SaveChangesAsync(CancellationToken ct) => _appDbContext.SaveChangesAsync(ct);
    }
}
