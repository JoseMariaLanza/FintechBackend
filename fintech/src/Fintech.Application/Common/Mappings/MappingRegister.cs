using Fintech.Application.Accounts.DTOs;
using Fintech.Domain.Entities;
using Mapster;

namespace Fintech.Application.Common.Mappings
{
    public class MappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Account, AccountDto>();
        }
    }
}
