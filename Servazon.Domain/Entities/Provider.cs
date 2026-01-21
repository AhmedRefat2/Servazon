using Servazon.Domain.Common;
using Servazon.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class Provider : AuditableEntity
    {
        public string UserId { get; set; } = null!;

        public string? Bio { get; set; }
        public int? YearsOfExperience { get; set; }
        public string NationalIdImageUrl { get; set; } = null!;
        public ProviderVerificationStatus VerificationStatus { get; set; }

        public double RatingAverage { get; set; }
        public int TotalCompletedOrders { get; set; }

        public ApplicationUser User { get; set; } = null!;
        public ICollection<ProviderService> ProviderServices { get; set; } = new HashSet<ProviderService>();
        public ICollection<ServiceRequest> AssignedRequests { get; set; } = new HashSet<ServiceRequest>();
        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
    }
}
