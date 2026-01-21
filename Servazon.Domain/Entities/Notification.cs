using Servazon.Domain.Common;
using Servazon.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class Notification : AuditableEntity
    {
        public string UserId { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Body { get; set; } = null!;
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
