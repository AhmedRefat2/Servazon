using Servazon.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Domain.Entities
{
    public class Address : AuditableEntity
    {
        public string UserId { get; set; } = null!;

        public string Label { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? Region { get; set; }

        public bool IsDefault { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
