using Servazon.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class ProviderService : AuditableEntity
    {
        public Guid ProviderId { get; set; }
        public Guid CategoryId { get; set; }

        public decimal BasePrice { get; set; }
        public int? EstimatedDuration { get; set; }

        public bool IsActive { get; set; }

        public Provider Provider { get; set; } = null!;
        public Category Category { get; set; } = null!;
    }
}
