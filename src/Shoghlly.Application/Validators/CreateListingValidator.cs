using FluentValidation;
using Shoghlly.Application.DTOs.Listings;
using Shoghlly.Domain.Enums;
using Shoghlly.Application.DTOs.Listings;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Validators;

public class CreateListingValidator : AbstractValidator<CreateListingDto>
{
    public CreateListingValidator()
    {
        RuleFor(x => x.ProviderId).GreaterThan(0);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.PricingType).IsInEnum();

        
        When(x => x.PricingType is PricingType.Fixed or PricingType.StartingFrom, () =>
        {
            RuleFor(x => x.Price).NotNull().GreaterThan(0m).LessThanOrEqualTo(1_000_000m);
            RuleFor(x => x.Unit).Null().WithMessage("A unit is only used with per-unit pricing.");
        });

       
        When(x => x.PricingType == PricingType.PerUnit, () =>
        {
            RuleFor(x => x.Price).NotNull().GreaterThan(0m).LessThanOrEqualTo(1_000_000m);
            RuleFor(x => x.Unit).NotNull().IsInEnum();
        });

        
        When(x => x.PricingType == PricingType.AfterInspection, () =>
        {
            RuleFor(x => x.Price).Null().WithMessage("A price can't be set when pricing is after inspection.");
            RuleFor(x => x.Unit).Null().WithMessage("A unit can't be set when pricing is after inspection.");
        });
    }
}

public class UpdateListingValidator : AbstractValidator<UpdateListingDto>
{
    public UpdateListingValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.PricingType).IsInEnum();

        RuleFor(x => x.Status)
            .IsInEnum()
            .NotEqual(ListingStatus.Removed)
            .WithMessage("Use DELETE to remove a listing.");

        When(x => x.PricingType is PricingType.Fixed or PricingType.StartingFrom, () =>
        {
            RuleFor(x => x.Price).NotNull().GreaterThan(0m).LessThanOrEqualTo(1_000_000m);
            RuleFor(x => x.Unit).Null().WithMessage("A unit is only used with per-unit pricing.");
        });

        When(x => x.PricingType == PricingType.PerUnit, () =>
        {
            RuleFor(x => x.Price).NotNull().GreaterThan(0m).LessThanOrEqualTo(1_000_000m);
            RuleFor(x => x.Unit).NotNull().IsInEnum();
        });

        When(x => x.PricingType == PricingType.AfterInspection, () =>
        {
            RuleFor(x => x.Price).Null().WithMessage("A price can't be set when pricing is after inspection.");
            RuleFor(x => x.Unit).Null().WithMessage("A unit can't be set when pricing is after inspection.");
        });
    }
}