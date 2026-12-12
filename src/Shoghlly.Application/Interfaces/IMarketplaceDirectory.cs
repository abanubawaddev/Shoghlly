namespace Shoghlly.Application.Interfaces;

public record ProviderInfo(int Id, int OwnerUserId, string DisplayName, IReadOnlyList<int> GovernorateIds);

public interface IMarketplaceDirectory
{
    Task<ProviderInfo?> GetProviderAsync(int providerId, CancellationToken ct = default);
    Task<List<ProviderInfo>> GetProvidersOwnedByAsync(int userId, CancellationToken ct = default);
    Task<bool> SubCategoryExistsAsync(int categoryId, CancellationToken ct = default);
    Task<bool> CityExistsAsync(int cityId, CancellationToken ct = default);
    Task<bool> GovernoratesActiveAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);
    Task<bool> ListingBelongsToAsync(int listingId, int providerId, CancellationToken ct = default);
}