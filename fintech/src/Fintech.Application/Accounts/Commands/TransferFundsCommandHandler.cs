using Fintech.Application.Common.Interfaces;
using Fintech.Shared.Events;
using Fintech.Shared.Messaging;
using MediatR;

namespace Fintech.Application.Accounts.Commands
{
    public sealed class TransferFundsCommandHandler : IRequestHandler<TransferFundsCommand, Unit>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IEventBus _eventBus;

        public TransferFundsCommandHandler(IAccountRepository accountRepository, IEventBus eventBus)
        {
            _accountRepository = accountRepository;
            _eventBus = eventBus;
        }

        public async Task<Unit> Handle(TransferFundsCommand request, CancellationToken ct)
        {
            var from = await _accountRepository.GetByIdAsync(request.FromAccountId);
            var to = await _accountRepository.GetByIdAsync(request.ToAccountId);

            if (from is null || to is null)
                throw new KeyNotFoundException("Some of the specified accounts does not exists.");

            from.Debit(request.Amount);
            to.Credit(request.Amount);

            var saved = await _accountRepository.SaveChangesAsync(ct);
            if (saved > 0)
            {
                var evt = new TransferCompleted(
                TransferId: Guid.NewGuid(),
                FromAccountId: from.Id,
                ToAccountId: to.Id,
                Amount: request.Amount,
                OccurredAt: DateTime.UtcNow
            );

                await _eventBus.PublishAsync(evt, routingKey: "transfers.completed", ct);

            }
            return Unit.Value;
        }
    }
}
