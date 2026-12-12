using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Interfaces;

public interface IProviderRepository : IRepository<Provider>
{
    Task<Provider?> GetDetailsAsync(int id, CancellationToken ct = default);

    Task<Provider?> GetForUpdateAsync(int id, CancellationToken ct = default);

    Task<List<Provider>> GetByOwnerAsync(int ownerUserId, CancellationToken ct = default);

    Task<bool> OwnerHasTypeAsync(int ownerUserId, ProviderType type, CancellationToken ct = default);

    Task<List<PortfolioItem>> GetPortfolioAsync(int providerId, CancellationToken ct = default);
    Task<PortfolioItem?> GetPortfolioItemAsync(int providerId, int itemId, CancellationToken ct = default); // tracked, Images loaded
    Task<int> CountPortfolioItemsAsync(int providerId, CancellationToken ct = default);
    Task AddPortfolioItemAsync(PortfolioItem item, CancellationToken ct = default);
    void RemovePortfolioItem(PortfolioItem item);
    void RemovePortfolioImage(PortfolioImage image);
}