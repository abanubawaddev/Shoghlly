using Shoghlly.Application.Common;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Application.Common;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Application.Interfaces;

public interface IListingRepository : IRepository<ServiceListing>
{
    Task<ServiceListing?> GetDetailsAsync(int id, CancellationToken ct = default);

    Task<ServiceListing?> GetForUpdateAsync(int id, CancellationToken ct = default);

    Task<PagedResult<ServiceListing>> GetByProviderAsync(
        int providerId, bool includeInactive, int page, int pageSize, CancellationToken ct = default);

    void RemoveImage(ListingImage image);
}