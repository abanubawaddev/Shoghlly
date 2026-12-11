using FluentValidation;
using Shoghlly.Application.DTOs.Bookings;

namespace Shoghlly.Application.Validators;

public class CreateBookingValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.OfferId).GreaterThan(0);
        RuleFor(x => x.ScheduledAt).GreaterThan(_ => DateTime.UtcNow)
            .WithMessage("The scheduled date must be in the future.");
        RuleFor(x => x.CityId).GreaterThan(0);
        RuleFor(x => x.AddressText).NotEmpty().MaximumLength(300);
    }
}
