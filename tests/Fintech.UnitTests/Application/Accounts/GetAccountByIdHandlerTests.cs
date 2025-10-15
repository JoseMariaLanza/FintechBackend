using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fintech.Application.Common.Interfaces;
using MapsterMapper;
using Fintech.Domain.Entities;
using Fintech.Application.Accounts.Queries.GetById;
using FluentAssertions;
using Fintech.Application.Accounts.DTOs;

namespace Fintech.UnitTests.Application.Accounts
{
    public class GetAccountByIdHandlerTests
    {
        [Fact]
        public async Task Returns_null_when_account_not_found()
        {
            var repo = Substitute.For<IAccountRepository>();
            var mapper = Substitute.For<IMapper>();
            repo.GetByIdAsync(Arg.Any<Guid>()).Returns((Account?) null);

            var handler = new GetAccountByIdHandler(repo, mapper);

            var dto = await handler.Handle(new GetAccountByIdQuery(Guid.NewGuid()), CancellationToken.None);

            dto.Should().BeNull();
        }

        [Fact]
        public async Task Returns_dto_when_account_exists()
        {
            var id = Guid.NewGuid();
            var entity = new Account(id, "Owner", 123m);

            var repo = Substitute.For<IAccountRepository>();
            repo.GetByIdAsync(id).Returns(entity);

            var mapper = Substitute.For<IMapper>();
            mapper.Map<AccountDto>(entity).Returns(new AccountDto
            {
                Id = id,
                OwnerName = "Owner",
                Balance = 123m
            });

            var handler = new GetAccountByIdHandler(repo, mapper);

            var dto = await handler.Handle(new GetAccountByIdQuery(id), CancellationToken.None);

            dto.Should().NotBeNull();
            dto.Id.Should().Be(id);
            dto.OwnerName.Should().Be("Owner");
            dto.Balance.Should().Be(123m);
        }
    }
}
