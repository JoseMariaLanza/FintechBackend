using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintech.Shared.Events
{
    public sealed record TransferCompleted(
        Guid TransferId,
        Guid FromAccountId,
        Guid ToAccountId,
        decimal Amount,
        DateTime OccurredAt
    );
}
