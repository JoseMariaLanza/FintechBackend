using Fintech.Application.Accounts.Commands;
using Fintech.Application.Common.Interfaces;
using Fintech.Domain.Entities;
using Fintech.Shared.Messaging;
using FluentAssertions;
using MediatR;
using NSubstitute;

namespace Fintech.UnitTests.Application.Accounts
{
    public class TransferFundsCommandHandlerTests
    {
        [Fact]
        public async Task Fails_when_insufficient_balance_and_does_not_save()
        {
            var repo = Substitute.For<IAccountRepository>();
            var bus = new InMemoryEventBus();
            InMemoryEventBus.ClearAll();

            var from = new Account(Guid.NewGuid(), "A", 50m);
            var to = new Account(Guid.NewGuid(), "B", 0m);

            repo.GetByIdAsync(from.Id).Returns(from);
            repo.GetByIdAsync(to.Id).Returns(to);

            //var handler = new TransferFundsCommandHandler(repo, /* mapper */ null!, /* bus (P2) */ null!);
            var handler = new TransferFundsCommandHandler(repo, bus);

            var cmd = new TransferFundsCommand();
            cmd.FromAccountId = from.Id;
            cmd.ToAccountId = to.Id;
            cmd.Amount = 100m;

            Func<Task> act = () => handler.Handle(cmd, default);

            await act.Should().ThrowAsync<InvalidOperationException>();
            await repo.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task Fails_when_any_account_is_missing_and_does_not_save()
        {
            var repo = Substitute.For<IAccountRepository>();
            var bus = new InMemoryEventBus();
            InMemoryEventBus.ClearAll();

            var existing = new Account(Guid.NewGuid(), "A", 100m);
            var missingId = Guid.NewGuid();

            repo.GetByIdAsync(existing.Id).Returns(existing);
            repo.GetByIdAsync(missingId).Returns((Account?)null);

            var handler = new TransferFundsCommandHandler(repo, bus);

            var cmd = new TransferFundsCommand
            {
                FromAccountId = existing.Id,
                ToAccountId = missingId,
                Amount = 10m
            };

            Func<Task> act = () => handler.Handle(cmd, default);

            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Some of the specified accounts does not exists.");
            await repo.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task Succeeds_when_enough_balance_and_saves_once()
        {
            var repo = Substitute.For<IAccountRepository>();
            var bus = new InMemoryEventBus();
            InMemoryEventBus.ClearAll();

            var from = new Account(Guid.NewGuid(), "A", 150m);
            var to = new Account(Guid.NewGuid(), "B", 10m);

            repo.GetByIdAsync(from.Id).Returns(from);
            repo.GetByIdAsync(to.Id).Returns(to);

            var handler = new TransferFundsCommandHandler(repo, bus);

            var cmd = new TransferFundsCommand
            {
                FromAccountId = from.Id,
                ToAccountId = to.Id,
                Amount = 50m
            };

            var result = await handler.Handle(cmd, default);

            result.Should().Be(Unit.Value);
            from.Balance.Should().Be(100m);
            to.Balance.Should().Be(60m);
            await repo.Received(1).SaveChangesAsync();
        }
    }
}
