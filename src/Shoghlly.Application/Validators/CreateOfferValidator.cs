using FluentValidation;
using Shoghlly.Application.DTOs.Offers;

namespace Shoghlly.Application.Validators;

public class CreateOfferValidator : AbstractValidator<CreateOfferDto>
{
    public CreateOfferValidator()
    {
        RuleFor(x => x.ProviderId).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.DurationDays).GreaterThan(0).When(x => x.DurationDays.HasValue);
    }
}

public class UpdateOfferValidator : AbstractValidator<UpdateOfferDto>
{
    public UpdateOfferValidator()
    {
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.DurationDays).GreaterThan(0).When(x => x.DurationDays.HasValue);
    }
}

public class AcceptOfferValidator : AbstractValidator<AcceptOfferDto>
{
    public AcceptOfferValidator()
    {
        RuleFor(x => x.ScheduledAt).Must(d => d > DateTime.UtcNow).WithMessage("Appointment must be in the future.");
        RuleFor(x => x.CityId).GreaterThan(0);
        RuleFor(x => x.AddressText).NotEmpty().MaximumLength(300);
    }
}