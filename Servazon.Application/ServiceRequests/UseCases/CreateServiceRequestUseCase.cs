using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Servazon.Application.ServiceRequests.DTOs;
using Servazon.Application.ServiceRequests.Interfaces;
using Servazon.Domain.Entities;
using Servazon.Domain.Enums;
using Servazon.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Application.ServiceRequests.UseCases
{
    internal class CreateServiceRequestUseCase : IServiceRequestService
    {
        private readonly ServazonContext _dbContext;
        private readonly IValidator<CreateServiceRequestDto> _validator;

        public CreateServiceRequestUseCase(
            ServazonContext dbContext,
            IValidator<CreateServiceRequestDto> validator)
        {
            _dbContext = dbContext;
            _validator = validator;
        }

        public async Task<ServiceRequestResponseDto> CreateAsync(CreateServiceRequestDto serviceRequestDto, 
            string customerId, CancellationToken cancellationToken = default)
        {
            // 1. Validate the input DTO
            var validationResult = await _validator.ValidateAsync(serviceRequestDto, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            // 2. Check If Category Exists
            var categoryExists = await _dbContext.Categories.AnyAsync(c => c.Id == serviceRequestDto.CategoryId, 
                cancellationToken);

            if (!categoryExists)
                throw new InvalidOperationException("Category does not exist.");

            // 3. Check If Address Belongs to Customer

            var addressExists = await _dbContext.Addresses
                .AnyAsync(a => a.Id == serviceRequestDto.AddressId && a.UserId == customerId, 
                cancellationToken);

            if (!addressExists)
                throw new InvalidOperationException("Address does not belong to the current user.");

            // 4️. Create ServiceRequest entity
            var serviceRequest = new ServiceRequest
            {
                CustomerId = customerId,
                CategoryId = serviceRequestDto.CategoryId,
                AddressId = serviceRequestDto.AddressId,
                Description = serviceRequestDto.Description,
                ImageUrls = serviceRequestDto.ImageUrls,
                ScheduledTime = serviceRequestDto.ScheduledTime,
                CurrentStatus = ServiceRequestStatus.Requested,
                CreatedAt = DateTime.UtcNow
            };


            // 5. Save to Database
            _dbContext.ServiceRequests.Add(serviceRequest);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // 6. Map to Response DTO
            return new ServiceRequestResponseDto
            {
                Id = serviceRequest.Id,
                Status = serviceRequest.CurrentStatus.ToString(),
                CreatedAt = serviceRequest.CreatedAt,
                CategoryId = serviceRequest.CategoryId,
                AddressId = serviceRequest.AddressId
            };
        }
    }
}
