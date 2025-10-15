using Fintech.Application.Common.Interfaces;
using MediatR;

namespace Fintech.Application.Accounts.Commands
{
    public sealed class TransferFundsCommandHandler : IRequestHandler<TransferFundsCommand, Unit>
    {
        private readonly IAccountRepository _accountRepository;
        public TransferFundsCommandHandler(IAccountRepository accountRepository) => _accountRepository = accountRepository;

        public async Task<Unit> Handle(TransferFundsCommand request, CancellationToken ct)
        {
            var from = await _accountRepository.GetByIdAsync(request.FromAccountId);
            var to = await _accountRepository.GetByIdAsync(request.ToAccountId);

            if (from is null || to is null)
                throw new KeyNotFoundException("Some of the specified accounts does not exists.");

            from.Debit(request.Amount);
            to.Credit(request.Amount);

            await _accountRepository.SaveChangesAsync();
            return Unit.Value;
        }
    }
}
