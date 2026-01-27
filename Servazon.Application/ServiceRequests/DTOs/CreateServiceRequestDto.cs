using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Application.ServiceRequests.DTOs
{
    public class CreateServiceRequestDto
    {
        public Guid CategoryId { get; set; }
        public Guid AddressId { get; set; }

        public string Description { get; set; } = null!;

        /// <summary>
        /// JSON string of image URLs (optional)
        /// </summary>
        public string? ImageUrls { get; set; }

        /// <summary>
        /// If null => immediate request
        /// </summary>
        public DateTime? ScheduledTime { get; set; }
    }
}
