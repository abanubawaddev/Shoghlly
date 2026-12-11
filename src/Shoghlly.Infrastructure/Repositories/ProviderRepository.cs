using Microsoft.EntityFrameworkCore;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Infrastructure.Repositories;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class ProviderRepository(AppDbContext context) : Repository<Provider>(context), IProviderRepository
{
    public async Task<Provider?> GetDetailsAsync(int id, CancellationToken ct = default)
        => await Context.Set<Provider>()
            .AsNoTracking()
            .Include(p => p.City)
            .Include(p => p.Areas)
            .Include(p => p.PortfolioItems).ThenInclude(i => i.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id && p.Owner.IsActive, ct);

    public async Task<Provider?> GetForUpdateAsync(int id, CancellationToken ct = default)
        => await Context.Set<Provider>()
            .Include(p => p.Areas)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<List<Provider>> GetByOwnerAsync(int ownerUserId, CancellationToken ct = default)
        => await Context.Set<Provider>()
            .AsNoTracking()
            .Include(p => p.City)
            .Include(p => p.Areas)
            .Where(p => p.OwnerUserId == ownerUserId)
            .OrderBy(p => p.Type)
            .AsSplitQuery()
            .ToListAsync(ct);

    public async Task<bool> OwnerHasTypeAsync(int ownerUserId, ProviderType type, CancellationToken ct = default)
        => await Context.Set<Provider>().AnyAsync(p => p.OwnerUserId == ownerUserId && p.Type == type, ct);

    // ---------- Portfolio ----------

    public async Task<List<PortfolioItem>> GetPortfolioAsync(int providerId, CancellationToken ct = default)
        => await Context.Set<PortfolioItem>()
            .AsNoTracking()
            .Include(i => i.Images)
            .Where(i => i.ProviderId == providerId)
            .OrderByDescending(i => i.CreatedAt)
            .AsSplitQuery()
            .ToListAsync(ct);

    public async Task<PortfolioItem?> GetPortfolioItemAsync(int providerId, int itemId, CancellationToken ct = default)
        => await Context.Set<PortfolioItem>()
            .Include(i => i.Images)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.ProviderId == providerId, ct);

    public async Task<int> CountPortfolioItemsAsync(int providerId, CancellationToken ct = default)
        => await Context.Set<PortfolioItem>().CountAsync(i => i.ProviderId == providerId, ct);

    public async Task AddPortfolioItemAsync(PortfolioItem item, CancellationToken ct = default)
        => await Context.Set<PortfolioItem>().AddAsync(item, ct);

    public void RemovePortfolioItem(PortfolioItem item) => Context.Set<PortfolioItem>().Remove(item);

    public void RemovePortfolioImage(PortfolioImage image) => Context.Set<PortfolioImage>().Remove(image);
}