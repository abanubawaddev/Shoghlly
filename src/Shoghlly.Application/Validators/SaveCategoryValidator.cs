using FluentValidation;
using Shoghlly.Application.DTOs.Categories;
using Shoghlly.Application.DTOs.Categories;

namespace Shoghlly.Application.Validators;

public class SaveCategoryValidator : AbstractValidator<SaveCategoryDto>
{
    public SaveCategoryValidator()
    {
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(100);
        RuleFor(x => x.IconUrl).MaximumLength(500);
        RuleFor(x => x.ParentId).GreaterThan(0).When(x => x.ParentId.HasValue);
    }
}