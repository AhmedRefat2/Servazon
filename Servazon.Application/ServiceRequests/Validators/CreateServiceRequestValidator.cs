using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Validators;
using Servazon.Application.ServiceRequests.DTOs;

namespace Servazon.Application.ServiceRequests.Validators
{
    public class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequestDto>
    {
        public CreateServiceRequestValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("CategoryId is required.");

            RuleFor(x => x.AddressId)
              .NotEmpty()
              .WithMessage("Address is required.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description is required.")
                .MinimumLength(10)
                .WithMessage("Description must be at least 10 characters.")
                .MaximumLength(2000)
                .WithMessage("Description must not exceed 2000 characters.");

            RuleFor(x => x.ScheduledTime)
                .Must(BeInTheFuture)
                .When(x => x.ScheduledTime.HasValue)
                .WithMessage("Scheduled time must be in the future.");

        }

        private bool BeInTheFuture(DateTime? scheduledTime)
            => scheduledTime > DateTime.UtcNow;

    }
}
