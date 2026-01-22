using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Application.ServiceRequests.DTOs
{
    public class ServiceRequestResponseDto
    {
        public Guid Id { get; set; }

        public string Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public Guid CategoryId { get; set; }
        public Guid AddressId { get; set; }
    }
}
