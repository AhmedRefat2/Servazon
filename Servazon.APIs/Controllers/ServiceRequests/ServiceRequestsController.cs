using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Servazon.Application.ServiceRequests.DTOs;
using Servazon.Application.ServiceRequests.Interfaces;
using System.Security.Claims;

namespace Servazon.APIs.Controllers.ServiceRequests
{
    [ApiController]
    [Route("api/service-requests")]
    [Authorize(Roles = "Customer")]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IServiceRequestService _service;
        public ServiceRequestsController(IServiceRequestService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ServiceRequestResponseDto), 201)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<ServiceRequestResponseDto>> Create([FromBody] CreateServiceRequestDto dto,
            CancellationToken cancellationToken)
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(customerId))
                return Unauthorized();

            var result = await _service.CreateAsync(
                dto,
                customerId,
                cancellationToken);

            return CreatedAtAction(nameof(Create), new {id = result.Id }, result);
        }
    }
}
