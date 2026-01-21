using Servazon.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class ChatMessage : AuditableEntity
    {
        public Guid ServiceRequestId { get; set; }

        public string SenderId { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;

        public string? Message { get; set; }
        public string? MediaUrl { get; set; }

        public ApplicationUser Sender { get; set; } = null!;
        public ApplicationUser Receiver { get; set; } = null!;
        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
