using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Common;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Reviews;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class ReviewRepository(AppDbContext context) : Repository<Review>(context), IReviewRepository
{
    public async Task<Review?> GetDetailsAsync(int id, CancellationToken ct = default)
        => await Set.AsNoTracking()
            .Include(r => r.Reviewer)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<PagedResult<Review>> GetForProviderAsync(
        int providerId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = Set.AsNoTracking()
            .Include(r => r.Reviewer)
            .Where(r => r.Direction == ReviewDirection.CustomerToProvider
                        && !r.IsHidden
                        && r.Booking.ProviderId == providerId);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Review>(items, total, page, pageSize);
    }

    public async Task<List<Review>> GetForBookingAsync(int bookingId, CancellationToken ct = default)
        => await Set.AsNoTracking()
            .Include(r => r.Reviewer)
            .Where(r => r.BookingId == bookingId && !r.IsHidden)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(ct);

    public async Task<Dictionary<int, ProviderRatingSummary>> GetProviderRatingsAsync(
        IReadOnlyCollection<int> providerIds, CancellationToken ct = default)
    {
        var ids = providerIds.ToList();
        var rows = await Set.AsNoTracking()
            .Where(r => r.Direction == ReviewDirection.CustomerToProvider
                        && !r.IsHidden
                        && ids.Contains(r.Booking.ProviderId))
            .GroupBy(r => r.Booking.ProviderId)
            .Select(g => new { ProviderId = g.Key, Average = g.Average(r => (double)r.OverallRating), Count = g.Count() })
            .ToListAsync(ct);

        return rows.ToDictionary(x => x.ProviderId, x => new ProviderRatingSummary(x.ProviderId, x.Average, x.Count));
    }
}
