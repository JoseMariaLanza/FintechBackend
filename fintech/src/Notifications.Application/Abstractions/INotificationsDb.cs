using Notifications.Application.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notifications.Application.Abstractions
{
    public interface INotificationsDb
    {
        Task<bool> ExistsByTransferIdAsync(Guid transferId, CancellationToken ct = default);
        Task AddAsync(Notification notification, CancellationToken ct = default);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
