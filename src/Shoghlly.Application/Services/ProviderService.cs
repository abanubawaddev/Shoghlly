using AutoMapper;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;
using Shoghlly.Application.DTOs.Providers;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class ProviderService(
    IProviderRepository providers,
    IUserRepository users,
    IRepository<City> cities,
    IFileStorageService fileStorage,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IProviderService
{
    private const int MaxPortfolioItems = 50;
    private const int MaxImagesPerPortfolioItem = 10;

    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];

   

    public async Task<ProviderDto> CreateAsync(CreateProviderDto dto, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();

        if (await providers.OwnerHasTypeAsync(userId, dto.Type, ct))
            throw new DomainException($"You already have a {dto.Type} provider profile.");

        // A provider always works in its own city, plus any extra areas
        var areaIds = (dto.AreaCityIds ?? new List<int>()).Distinct().ToList();
        if (!areaIds.Contains(dto.CityId))
            areaIds.Add(dto.CityId);

        await EnsureCityIsAvailableAsync(dto.CityId, ct);
        await EnsureAreasAreAvailableAsync(areaIds, ct);

        var provider = new Provider
        {
            OwnerUserId = userId,
            Type = dto.Type,
            DisplayName = dto.DisplayName.Trim(),
            Bio = dto.Bio?.Trim(),
            CityId = dto.CityId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude
        };

        if (dto.Type == ProviderType.Company)
        {
            provider.CommercialRegNo = dto.CommercialRegNo?.Trim();
            provider.Address = dto.Address?.Trim();
        }

        foreach (var cityId in areaIds)
            provider.Areas.Add(new ProviderArea { CityId = cityId });

        await providers.AddAsync(provider, ct);
        await GrantProviderRoleAsync(userId, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetByIdAsync(provider.Id, ct);
    }

    public async Task<ProviderDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var provider = await providers.GetDetailsAsync(id, ct)
                       ?? throw new NotFoundException(nameof(Provider), id);

        return mapper.Map<ProviderDto>(provider);
    }

    public async Task<IReadOnlyList<ProviderDto>> GetMineAsync(CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        var items = await providers.GetByOwnerAsync(userId, ct);

        return mapper.Map<List<ProviderDto>>(items);
    }

    public async Task<ProviderDto> UpdateAsync(int id, UpdateProviderDto dto, CancellationToken ct = default)
    {
        var provider = await GetOwnedAsync(id, ct);

        if (provider.Type == ProviderType.Company)
        {
            if (string.IsNullOrWhiteSpace(dto.Address))
                throw new DomainException("The address is required for a company profile.");

            provider.CommercialRegNo = dto.CommercialRegNo?.Trim();
            provider.Address = dto.Address.Trim();
        }
        else if (dto.CommercialRegNo is not null || dto.Address is not null)
        {
            throw new DomainException("Company details are only allowed for a company profile.");
        }

        if (provider.CityId != dto.CityId)
        {
            await EnsureCityIsAvailableAsync(dto.CityId, ct);
            provider.CityId = dto.CityId;
        }

        if (dto.AreaCityIds is not null)
            await ReplaceAreasAsync(provider, dto.AreaCityIds, dto.CityId, ct);

        provider.DisplayName = dto.DisplayName.Trim();
        provider.Bio = dto.Bio?.Trim();
        provider.Latitude = dto.Latitude;
        provider.Longitude = dto.Longitude;
        provider.IsAvailableNow = dto.IsAvailableNow;

        await unitOfWork.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task<ProviderDto> SetAvailabilityAsync(int id, bool isAvailableNow, CancellationToken ct = default)
    {
        var provider = await GetOwnedAsync(id, ct);

        provider.IsAvailableNow = isAvailableNow;
        await unitOfWork.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task<ProviderDto> SetLogoAsync(int id, Stream content, string fileName, CancellationToken ct = default)
    {
        var provider = await GetOwnedAsync(id, ct);

        if (provider.Type != ProviderType.Company)
            throw new DomainException("Only company profiles can have a logo.");

        EnsureImage(fileName);

        var oldUrl = provider.LogoUrl;
        var newUrl = await fileStorage.SaveAsync(content, fileName, "logos", ct);

        try
        {
            provider.LogoUrl = newUrl;
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch
        {
            await fileStorage.DeleteAsync(newUrl, ct);
            throw;
        }

        if (!string.IsNullOrEmpty(oldUrl))
            await fileStorage.DeleteAsync(oldUrl, ct);

        return await GetByIdAsync(id, ct);
    }


    public async Task<IReadOnlyList<PortfolioItemDto>> GetPortfolioAsync(int providerId, CancellationToken ct = default)
    {
        if (!await providers.AnyAsync(p => p.Id == providerId && p.Owner.IsActive, ct))
            throw new NotFoundException(nameof(Provider), providerId);

        var items = await providers.GetPortfolioAsync(providerId, ct);

        return mapper.Map<List<PortfolioItemDto>>(items);
    }

    public async Task<PortfolioItemDto> AddPortfolioItemAsync(int providerId, CreatePortfolioItemDto dto, CancellationToken ct = default)
    {
        await GetOwnedAsync(providerId, ct);

        if (await providers.CountPortfolioItemsAsync(providerId, ct) >= MaxPortfolioItems)
            throw new DomainException($"A provider can have at most {MaxPortfolioItems} portfolio items.");

        var item = new PortfolioItem
        {
            ProviderId = providerId,
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim()
        };

        await providers.AddPortfolioItemAsync(item, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<PortfolioItemDto>(item);
    }

    public async Task<PortfolioItemDto> AddPortfolioImageAsync(
        int providerId, int itemId, Stream content, string fileName, CancellationToken ct = default)
    {
        await GetOwnedAsync(providerId, ct);

        var item = await providers.GetPortfolioItemAsync(providerId, itemId, ct)
                   ?? throw new NotFoundException(nameof(PortfolioItem), itemId);

        if (item.Images.Count >= MaxImagesPerPortfolioItem)
            throw new DomainException($"A portfolio item can have at most {MaxImagesPerPortfolioItem} images.");

        EnsureImage(fileName);

        var url = await fileStorage.SaveAsync(content, fileName, "portfolio", ct);

        try
        {
            item.Images.Add(new PortfolioImage { ImageUrl = url });
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch
        {
            await fileStorage.DeleteAsync(url, ct);
            throw;
        }

        return mapper.Map<PortfolioItemDto>(item);
    }

    public async Task RemovePortfolioImageAsync(int providerId, int itemId, int imageId, CancellationToken ct = default)
    {
        await GetOwnedAsync(providerId, ct);

        var item = await providers.GetPortfolioItemAsync(providerId, itemId, ct)
                   ?? throw new NotFoundException(nameof(PortfolioItem), itemId);

        var image = item.Images.FirstOrDefault(i => i.Id == imageId)
                    ?? throw new NotFoundException(nameof(PortfolioImage), imageId);

        var url = image.ImageUrl;

        providers.RemovePortfolioImage(image);
        await unitOfWork.SaveChangesAsync(ct);

        await fileStorage.DeleteAsync(url, ct);
    }

    public async Task DeletePortfolioItemAsync(int providerId, int itemId, CancellationToken ct = default)
    {
        await GetOwnedAsync(providerId, ct);

        var item = await providers.GetPortfolioItemAsync(providerId, itemId, ct)
                   ?? throw new NotFoundException(nameof(PortfolioItem), itemId);

        var urls = item.Images.Select(i => i.ImageUrl).ToList();

        providers.RemovePortfolioItem(item);
        await unitOfWork.SaveChangesAsync(ct);

        foreach (var url in urls)
            await fileStorage.DeleteAsync(url, ct);
    }

   
    private async Task<Provider> GetOwnedAsync(int providerId, CancellationToken ct)
    {
        var userId = currentUser.GetRequiredUserId();

        var provider = await providers.GetForUpdateAsync(providerId, ct)
                       ?? throw new NotFoundException(nameof(Provider), providerId);

        if (provider.OwnerUserId != userId)
            throw new ForbiddenException("You can only manage your own provider profile.");

        return provider;
    }

    private async Task GrantProviderRoleAsync(int userId, CancellationToken ct)
    {
        var user = await users.GetWithRolesAsync(userId, ct)
                   ?? throw new NotFoundException(nameof(User), userId);

        if (user.UserRoles.Any(ur => ur.Role.Name == RoleNames.Provider))
            return;

        var role = await users.GetRoleByNameAsync(RoleNames.Provider, ct)
                   ?? throw new DomainException("The Provider role does not exist. Check the role seed.");

        user.UserRoles.Add(new UserRole { RoleId = role.Id });
    }

   
    private async Task ReplaceAreasAsync(Provider provider, List<int> areaCityIds, int baseCityId, CancellationToken ct)
    {
        var wanted = areaCityIds.Distinct().ToList();
        if (!wanted.Contains(baseCityId))
            wanted.Add(baseCityId);

        var existing = provider.Areas.Select(a => a.CityId).ToHashSet();

        var toAdd = wanted.Where(id => !existing.Contains(id)).ToList();
        if (toAdd.Count > 0)
            await EnsureAreasAreAvailableAsync(toAdd, ct);

        
        foreach (var area in provider.Areas.Where(a => !wanted.Contains(a.CityId)).ToList())
            provider.Areas.Remove(area);

        foreach (var cityId in toAdd)
            provider.Areas.Add(new ProviderArea { CityId = cityId });
    }

    private async Task EnsureCityIsAvailableAsync(int cityId, CancellationToken ct)
    {
        if (!await cities.AnyAsync(c => c.Id == cityId && c.Governorate.IsActive, ct))
            throw new DomainException("The selected city doesn't exist or isn't covered yet.");
    }

    private async Task EnsureAreasAreAvailableAsync(List<int> cityIds, CancellationToken ct)
    {
        var validCount = await cities.CountAsync(c => cityIds.Contains(c.Id) && c.Governorate.IsActive, ct);

        if (validCount != cityIds.Count)
            throw new DomainException("One or more work areas don't exist or aren't covered yet.");
    }

    private static void EnsureImage(string fileName)
    {
        if (!ImageExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant()))
            throw new DomainException("Only JPG, PNG or WEBP images are allowed.");
    }
}