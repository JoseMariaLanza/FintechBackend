using Fintech.Application.Accounts.Commands;
using Fintech.Application.Accounts.DTOs;
using Fintech.Application.Accounts.Queries.GetById;
using Fintech.Application.Common.Interfaces;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public AccountsController(IAccountRepository accountRepository, IMapper mapper, IMediator mediator)
        {
            _accountRepository = accountRepository;
            _mapper = mapper;
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AccountDto>> Get(Guid id)
        {
            //var account = await _accountRepository.GetByIdAsync(id);
            //if (account == null) return NotFound($"Account {id} not found.");
            //return Ok(_mapper.Map<AccountDto>(account));
            var dto = await _mediator.Send(new GetAccountByIdQuery(id));
            return dto is null ? NotFound(NotFound($"Account {id} not found.")) : Ok(dto);
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferFundsCommand command)
        {
            await _mediator.Send(command); // devuelve Unit, pero no lo usamos
            return NoContent();
        }
    }
}
