using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fintech.Shared.Messaging
{
    public interface IEventBus
    {
        Task PublishAsync<T>(T @event, string? routingKey  = null, CancellationToken ct = default);
    }
}
