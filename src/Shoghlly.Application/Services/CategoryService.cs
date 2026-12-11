using AutoMapper;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Exceptions;
using System.Linq.Expressions;
using Shoghlly.Application.DTOs.Categories;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class CategoryService(
    IRepository<Category> categories,
    IRepository<ServiceListing> listings,
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetTreeAsync(bool activeOnly, CancellationToken ct = default)
    {
        Expression<Func<Category, bool>>? filter = null;
        if (activeOnly)
            filter = c => c.IsActive;

        var all = await categories.ListAsync(filter, ct);
        var childrenByParent = all
            .Where(c => c.ParentId.HasValue)
            .ToLookup(c => c.ParentId!.Value);

        return all
            .Where(c => c.ParentId is null)
            .OrderBy(c => c.Id)
            .Select(parent =>
            {
                var dto = mapper.Map<CategoryDto>(parent);
                dto.Children = childrenByParent[parent.Id]
                    .OrderBy(c => c.Id)
                    .Select(child => mapper.Map<CategoryDto>(child))
                    .ToList();
                return dto;
            })
            .ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var category = await categories.GetByIdAsync(id, ct)
                       ?? throw new NotFoundException(nameof(Category), id);

        var dto = mapper.Map<CategoryDto>(category);

        if (category.ParentId is null)
        {
            var children = await categories.ListAsync(c => c.ParentId == id, ct);
            dto.Children = mapper.Map<List<CategoryDto>>(children.OrderBy(c => c.Id).ToList());
        }

        return dto;
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryDto dto, CancellationToken ct = default)
    {
        await EnsureValidParentAsync(dto.ParentId, null, ct);
        await EnsureNamesAreUniqueAsync(dto, null, ct);

        var category = new Category
        {
            ParentId = dto.ParentId,
            NameAr = dto.NameAr.Trim(),
            NameEn = dto.NameEn.Trim(),
            IconUrl = dto.IconUrl?.Trim(),
            IsActive = dto.IsActive
        };

        await categories.AddAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(int id, SaveCategoryDto dto, CancellationToken ct = default)
    {
        var category = await categories.GetByIdAsync(id, ct)
                       ?? throw new NotFoundException(nameof(Category), id);

        await EnsureValidParentAsync(dto.ParentId, id, ct);

        // A main category that has sub categories can't become a sub category (it would make 3 levels)
        if (dto.ParentId.HasValue && await categories.AnyAsync(c => c.ParentId == id, ct))
            throw new DomainException("This category has sub categories, so it can't become a sub category.");

        // Listings must stay under a sub category
        if (dto.ParentId is null && category.ParentId is not null
                                 && await listings.AnyAsync(l => l.CategoryId == id, ct))
            throw new DomainException("This sub category has listings, so it can't become a main category.");

        await EnsureNamesAreUniqueAsync(dto, id, ct);

        category.ParentId = dto.ParentId;
        category.NameAr = dto.NameAr.Trim();
        category.NameEn = dto.NameEn.Trim();
        category.IconUrl = dto.IconUrl?.Trim();
        category.IsActive = dto.IsActive;

        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await categories.GetByIdAsync(id, ct)
                       ?? throw new NotFoundException(nameof(Category), id);

        if (await categories.AnyAsync(c => c.ParentId == id, ct))
            throw new DomainException("Delete or move the sub categories first.");

        if (await listings.AnyAsync(l => l.CategoryId == id, ct))
            throw new DomainException("This category has listings. Deactivate it instead of deleting it.");

        categories.Remove(category);
        await unitOfWork.SaveChangesAsync(ct);
    }

    // Two levels only: the parent must exist and must be a main category
    private async Task EnsureValidParentAsync(int? parentId, int? selfId, CancellationToken ct)
    {
        if (parentId is null)
            return;

        if (parentId == selfId)
            throw new DomainException("A category can't be its own parent.");

        var parent = await categories.GetByIdAsync(parentId.Value, ct)
                     ?? throw new NotFoundException(nameof(Category), parentId.Value);

        if (parent.ParentId is not null)
            throw new DomainException("Categories have two levels only. Choose a main category as the parent.");
    }

    private async Task EnsureNamesAreUniqueAsync(SaveCategoryDto dto, int? excludeId, CancellationToken ct)
    {
        var nameAr = dto.NameAr.Trim();
        var nameEn = dto.NameEn.Trim();
        var parentId = dto.ParentId;
        var skipId = excludeId ?? 0;

        if (await categories.AnyAsync(
                c => c.Id != skipId && c.ParentId == parentId && (c.NameAr == nameAr || c.NameEn == nameEn), ct))
            throw new DomainException("A category with the same name already exists at this level.");
    }
}