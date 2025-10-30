using Fintech.Application.Accounts.Commands;
using Fintech.Application.Common.Interfaces;
using Fintech.Domain.Entities;
using Fintech.Shared.Events;
using Fintech.Shared.Messaging;
using FluentAssertions;
using NSubstitute;

namespace Fintech.UnitTests.Application.Accounts
{
    public class TransferFundsCommandHandler_PublishesEventTests
    {
        [Fact]
        public async Task On_success_SaveChanges_Should_publish_TransferCompleted()
        {
            var repo = Substitute.For<IAccountRepository>();
            var bus = new InMemoryEventBus();
            InMemoryEventBus.ClearAll();

            var from = new Account(Guid.NewGuid(), "A", 1000m);
            var to = new Account(Guid.NewGuid(), "B", 0m);

            repo.GetByIdAsync(from.Id).Returns(Task.FromResult<Account?>(from));
            repo.GetByIdAsync(to.Id).Returns(Task.FromResult<Account?>(to));

            repo.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(1));

            var handler = new TransferFundsCommandHandler(repo, bus);
            var cmd = new TransferFundsCommand();
            cmd.FromAccountId = from.Id;
            cmd.ToAccountId = to.Id;
            cmd.Amount = 100m;

            await handler.Handle(cmd, default);

            var events = InMemoryEventBus.Drain<TransferCompleted>();
            events.Should().HaveCount(1);
            events[0].Amount.Should().Be(100m);
            events[0].FromAccountId.Should().Be(from.Id);
            events[0].ToAccountId.Should().Be(to.Id);
        }
    }
}
