using Shoghlly.Application.DTOs.Categories;

namespace Shoghlly.Application.Services.Interfaces;

public interface ICategoryService
{
    
    Task<IReadOnlyList<CategoryDto>> GetTreeAsync(bool activeOnly, CancellationToken ct = default);
    Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct = default);

   
    Task<CategoryDto> CreateAsync(SaveCategoryDto dto, CancellationToken ct = default);
    Task<CategoryDto> UpdateAsync(int id, SaveCategoryDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}