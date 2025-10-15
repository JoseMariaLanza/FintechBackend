using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Fintech.Domain.Entities;

namespace Fintech.UnitTests.Domain
{
    public class AccountTests
    {
        [Fact]
        public void Debit_throws_when_amount_exceeds_balance()
        {
            var acc = new Account(Guid.NewGuid(), "Owner", 100m);
            Action act = () => acc.Debit(150m);
            act.Should().Throw<InvalidOperationException>()
                .WithMessage("*Insufficient*");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Debit_throws_when_amount_not_positive(decimal amount)
        {
            var acc = new Account(Guid.NewGuid(), "Owner", 100m);
            Action act = () => acc.Debit(amount);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Fact]
        public void Credit_increases_balance()
        {
            var acc = new Account(Guid.NewGuid(), "Owner", 0m);
            acc.Credit(50m);
            acc.Balance.Should().Be(50m);
        }
    }
}
