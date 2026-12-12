using AutoMapper;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Listings;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class ListingService(
    IListingRepository listings,
    IProviderRepository providers,
    IRepository<Category> categories,
    IFileStorageService fileStorage,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IListingService
{
    private const int MaxImagesPerListing = 10;

    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<ListingDto> CreateAsync(CreateListingDto dto, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();

        var provider = await providers.GetByIdAsync(dto.ProviderId, ct)
                       ?? throw new NotFoundException(nameof(Provider), dto.ProviderId);

        if (provider.OwnerUserId != userId)
            throw new ForbiddenException("You can only add listings to your own provider profile.");

        await EnsureSubCategoryAsync(dto.CategoryId, ct);

        var listing = new ServiceListing
        {
            ProviderId = dto.ProviderId,
            CategoryId = dto.CategoryId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            PricingType = dto.PricingType,
            Price = dto.Price,
            Unit = dto.Unit,
            Status = ListingStatus.Active,
            CreatedBy = userId
        };

        await listings.AddAsync(listing, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await LoadDtoAsync(listing.Id, ct);
    }

    public async Task<ListingDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var listing = await listings.GetDetailsAsync(id, ct)
                      ?? throw new NotFoundException(nameof(ServiceListing), id);

        if (listing.Status != ListingStatus.Active && !IsOwnerOrStaff(listing))
            throw new NotFoundException(nameof(ServiceListing), id);

        return mapper.Map<ListingDto>(listing);
    }

    public async Task<PagedResult<ListingDto>> GetByProviderAsync(
        int providerId, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

     
        var includeInactive = false;
        if (currentUser.UserId is int userId)
        {
            includeInactive = currentUser.IsInRole(RoleNames.Admin)
                              || await providers.AnyAsync(p => p.Id == providerId && p.OwnerUserId == userId, ct);
        }

        var result = await listings.GetByProviderAsync(providerId, includeInactive, page, pageSize, ct);
        var items = mapper.Map<List<ListingDto>>(result.Items);

        return new PagedResult<ListingDto>(items, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<ListingDto> UpdateAsync(int id, UpdateListingDto dto, CancellationToken ct = default)
    {
        var listing = await GetOwnedAsync(id, ct);

        if (listing.CategoryId != dto.CategoryId)
        {
            await EnsureSubCategoryAsync(dto.CategoryId, ct);
            listing.CategoryId = dto.CategoryId;
        }

        listing.Title = dto.Title.Trim();
        listing.Description = dto.Description.Trim();
        listing.PricingType = dto.PricingType;
        listing.Price = dto.Price;
        listing.Unit = dto.Unit;
        listing.Status = dto.Status;

        await unitOfWork.SaveChangesAsync(ct);

        return await LoadDtoAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var listing = await GetOwnedAsync(id, ct);

      
        listing.Status = ListingStatus.Removed;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ListingDto> AddImageAsync(int id, Stream content, string fileName, CancellationToken ct = default)
    {
        var listing = await GetOwnedAsync(id, ct);

        if (listing.Images.Count >= MaxImagesPerListing)
            throw new DomainException($"A listing can have at most {MaxImagesPerListing} images.");

        EnsureImage(fileName);

        var url = await fileStorage.SaveAsync(content, fileName, "listings", ct);

        try
        {
            var nextOrder = listing.Images.Count == 0 ? 0 : listing.Images.Max(i => i.SortOrder) + 1;
            listing.Images.Add(new ListingImage { ImageUrl = url, SortOrder = nextOrder });
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch
        {
            await fileStorage.DeleteAsync(url, ct);
            throw;
        }

        return await LoadDtoAsync(id, ct);
    }

    public async Task RemoveImageAsync(int id, int imageId, CancellationToken ct = default)
    {
        var listing = await GetOwnedAsync(id, ct);

        var image = listing.Images.FirstOrDefault(i => i.Id == imageId)
                    ?? throw new NotFoundException(nameof(ListingImage), imageId);

        var url = image.ImageUrl;

        listings.RemoveImage(image);
        await unitOfWork.SaveChangesAsync(ct);

        await fileStorage.DeleteAsync(url, ct);
    }

   
    private async Task<ServiceListing> GetOwnedAsync(int id, CancellationToken ct)
    {
        var userId = currentUser.GetRequiredUserId();

        var listing = await listings.GetForUpdateAsync(id, ct)
                      ?? throw new NotFoundException(nameof(ServiceListing), id);

        if (listing.Provider.OwnerUserId != userId)
            throw new ForbiddenException("You can only manage your own listings.");

        return listing;
    }

    private async Task<ListingDto> LoadDtoAsync(int id, CancellationToken ct)
    {
        var listing = await listings.GetDetailsAsync(id, ct)
                      ?? throw new NotFoundException(nameof(ServiceListing), id);

        return mapper.Map<ListingDto>(listing);
    }

    private bool IsOwnerOrStaff(ServiceListing listing)
        => currentUser.UserId is int userId
           && (listing.Provider.OwnerUserId == userId
               || currentUser.IsInRole(RoleNames.Admin)
               || currentUser.IsInRole(RoleNames.Support));

    private async Task EnsureSubCategoryAsync(int categoryId, CancellationToken ct)
    {
        if (!await categories.AnyAsync(c => c.Id == categoryId && c.ParentId != null && c.IsActive, ct))
            throw new DomainException("The selected category doesn't exist or isn't a sub-category.");
    }

    private static void EnsureImage(string fileName)
    {
        if (!ImageExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant()))
            throw new DomainException("Only JPG, PNG or WEBP images are allowed.");
    }
}
