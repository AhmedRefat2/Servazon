using Servazon.Application.ServiceRequests.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Application.ServiceRequests.Interfaces
{
    internal interface IServiceRequestService
    {
        Task<ServiceRequestResponseDto> CreateAsync(CreateServiceRequestDto serviceRequestDto, string customerId,
            CancellationToken cancellationToken = default);
    }
}
