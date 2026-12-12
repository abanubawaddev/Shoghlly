using FluentValidation;
using Shoghlly.Application.DTOs.JobRequests;

namespace Shoghlly.Application.Validators;

public class CreateJobRequestValidator : AbstractValidator<CreateJobRequestDto>
{
    public CreateJobRequestValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.CityId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Budget).GreaterThan(0).When(x => x.Budget.HasValue);
        RuleFor(x => x.GovernorateIds).NotEmpty();
    }
}