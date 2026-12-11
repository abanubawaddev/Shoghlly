using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Common;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Bookings;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class BookingRepository(AppDbContext context) : Repository<Booking>(context), IBookingRepository
{
    public async Task<Booking?> GetDetailsAsync(int id, CancellationToken ct = default)
        => await Set
            .Include(b => b.Provider)
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<PagedResult<Booking>> GetPagedForUserAsync(
        int userId, bool asProvider, BookingStatus? status, int page, int pageSize, CancellationToken ct = default)
    {
        IQueryable<Booking> query = Set.AsNoTracking()
            .Include(b => b.Provider)
            .Include(b => b.Customer);

        query = asProvider
            ? query.Where(b => b.Provider.OwnerUserId == userId)
            : query.Where(b => b.CustomerId == userId);

        if (status is { } wanted)
            query = query.Where(b => b.Status == wanted);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Booking>(items, total, page, pageSize);
    }

    public async Task<Dictionary<int, int>> GetCompletedCountsAsync(
        IReadOnlyCollection<int> providerIds, CancellationToken ct = default)
    {
        var ids = providerIds.ToList();
        return await Set.AsNoTracking()
            .Where(b => ids.Contains(b.ProviderId) && b.Status == BookingStatus.Completed)
            .GroupBy(b => b.ProviderId)
            .Select(g => new { ProviderId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ProviderId, x => x.Count, ct);
    }
}
