using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class MarketplaceDirectory(AppDbContext db) : IMarketplaceDirectory
{
    public async Task<ProviderInfo?> GetProviderAsync(int providerId, CancellationToken ct = default)
    {
        var provider = await Providers().FirstOrDefaultAsync(p => p.Id == providerId, ct);
        return provider is null ? null : ToInfo(provider);
    }

    public async Task<List<ProviderInfo>> GetProvidersOwnedByAsync(int userId, CancellationToken ct = default)
        => (await Providers().Where(p => p.OwnerUserId == userId).ToListAsync(ct)).Select(ToInfo).ToList();

    public Task<bool> SubCategoryExistsAsync(int categoryId, CancellationToken ct = default)
        => db.Set<Category>().AnyAsync(c => c.Id == categoryId && c.ParentId != null && c.IsActive, ct);

    public Task<bool> CityExistsAsync(int cityId, CancellationToken ct = default)
        => db.Set<City>().AnyAsync(c => c.Id == cityId, ct);

    public async Task<bool> GovernoratesActiveAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
        => await db.Set<Governorate>().CountAsync(g => ids.Contains(g.Id) && g.IsActive, ct) == ids.Count;

    public Task<bool> ListingBelongsToAsync(int listingId, int providerId, CancellationToken ct = default)
        => db.Set<ServiceListing>().AnyAsync(l => l.Id == listingId && l.ProviderId == providerId
            && l.Status != ListingStatus.Removed, ct);

    private IQueryable<Provider> Providers()
        => db.Set<Provider>().AsNoTracking().Include(p => p.City)
            .Include(p => p.Areas).ThenInclude(a => a.City).AsSplitQuery();

    private static ProviderInfo ToInfo(Provider p) => new(p.Id, p.OwnerUserId, p.DisplayName,
        p.Areas.Select(a => a.City.GovernorateId).Append(p.City.GovernorateId).Distinct().ToList());
}