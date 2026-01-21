using Servazon.Domain.Common;
using Servazon.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class Payment : AuditableEntity
    {
        public Guid ServiceRequestId { get; set; }

        public decimal Amount { get; set; }
        public decimal PlatformCommission { get; set; }
        public decimal ProviderNetAmount { get; set; }

        public PaymentStatus Status { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

        public string? ProviderTransactionId { get; set; }

        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
