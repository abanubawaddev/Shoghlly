using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Common;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Infrastructure.Repositories;
using Shoghlly.Application.Common;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class ListingRepository(AppDbContext context) : Repository<ServiceListing>(context), IListingRepository
{
    public async Task<ServiceListing?> GetDetailsAsync(int id, CancellationToken ct = default)
        => await Context.Set<ServiceListing>()
            .AsNoTracking()
            .Include(l => l.Provider)
            .Include(l => l.Category)
            .Include(l => l.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync(l => l.Id == id && l.Status != ListingStatus.Removed, ct);

    public async Task<ServiceListing?> GetForUpdateAsync(int id, CancellationToken ct = default)
        => await Context.Set<ServiceListing>()
            .Include(l => l.Provider)
            .Include(l => l.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync(l => l.Id == id && l.Status != ListingStatus.Removed, ct);

    public async Task<PagedResult<ServiceListing>> GetByProviderAsync(
        int providerId, bool includeInactive, int page, int pageSize, CancellationToken ct = default)
    {
        IQueryable<ServiceListing> query = Context.Set<ServiceListing>()
            .AsNoTracking()
            .Where(l => l.ProviderId == providerId && l.Status != ListingStatus.Removed);

        if (!includeInactive)
            query = query.Where(l => l.Status == ListingStatus.Active);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Include(l => l.Provider)
            .Include(l => l.Category)
            .Include(l => l.Images)
            .OrderByDescending(l => l.CreatedAt)
            .ThenBy(l => l.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(ct);

        return new PagedResult<ServiceListing>(items, totalCount, page, pageSize);
    }

    public void RemoveImage(ListingImage image) => Context.Set<ListingImage>().Remove(image);
}