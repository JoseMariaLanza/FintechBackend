using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notifications.Application.Entities
{
    public sealed class Notification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Type { get; set; } = default;
        public string Payload { get; set; } = default;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
