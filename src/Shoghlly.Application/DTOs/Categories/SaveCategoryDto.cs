namespace Shoghlly.Application.DTOs.Categories;

public record SaveCategoryDto(
    int? ParentId,
    string NameAr,
    string NameEn,
    string? IconUrl,
    bool IsActive = true);