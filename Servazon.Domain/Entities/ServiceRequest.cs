using Servazon.Domain.Common;
using Servazon.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class ServiceRequest : AuditableEntity
    {
        public string CustomerId { get; set; } = null!;
        public Guid? ProviderId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid AddressId { get; set; }

        public string Description { get; set; } = null!;
        public string? ImageUrls { get; set; }
        public DateTime? ScheduledTime { get; set; }

        public ServiceRequestStatus CurrentStatus { get; set; }

        public ApplicationUser Customer { get; set; } = null!;
        public Provider? Provider { get; set; }
        public Category Category { get; set; } = null!;
        public Address Address { get; set; } = null!;

        public Payment? Payment { get; set; }
        public Review? Review { get; set; }
        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
    }
}