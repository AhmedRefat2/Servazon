using Servazon.Domain.Common;
using Servazon.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class Review : AuditableEntity
    {
        public Guid ServiceRequestId { get; set; }
        public string CustomerId { get; set; } = null!;
        public Guid ProviderId { get; set; }

        public int Rating { get; set; }
        public string? Comment { get; set; }

        public ServiceRequest ServiceRequest { get; set; } = null!;
        public ApplicationUser Customer { get; set; } = null!;
        public Provider Provider { get; set; } = null!;
    }
}
