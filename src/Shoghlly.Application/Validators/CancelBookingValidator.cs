using FluentValidation;
using Shoghlly.Application.DTOs.Bookings;

namespace Shoghlly.Application.Validators;

public class CancelBookingValidator : AbstractValidator<CancelBookingDto>
{
    public CancelBookingValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
