using Fintech.Application.Accounts.DTOs;
using MediatR;

namespace Fintech.Application.Accounts.Queries.GetById
{
    public sealed record GetAccountByIdQuery(Guid id) : IRequest<AccountDto?>;
}
