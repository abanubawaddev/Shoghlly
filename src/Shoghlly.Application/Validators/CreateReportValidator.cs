using FluentValidation;
using Shoghlly.Application.DTOs.Support;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Validators;

public class CreateReportValidator : AbstractValidator<CreateReportDto>
{
    public CreateReportValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
        RuleFor(x => x)
            .Must(x => x.ListingId.HasValue != x.ReportedUserId.HasValue)
            .WithMessage("Report either a listing or a user, not both.");
        RuleFor(x => x.ListingId).GreaterThan(0).When(x => x.ListingId.HasValue);
        RuleFor(x => x.ReportedUserId).GreaterThan(0).When(x => x.ReportedUserId.HasValue);
    }
}

// Small extra validator for the staff action; kept next to the create validator.
public class HandleReportValidator : AbstractValidator<HandleReportDto>
{
    public HandleReportValidator()
    {
        RuleFor(x => x.Status).IsInEnum().NotEqual(CaseStatus.Open)
            .WithMessage("A handled report cannot go back to Open.");
    }
}
