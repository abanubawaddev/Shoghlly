namespace Shoghlly.Application.DTOs.Categories;

public class CategoryDto
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public bool IsActive { get; set; }

    public List<CategoryDto> Children { get; set; } = new();
}