using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Common;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class JobRequestRepository(AppDbContext context) : Repository<JobRequest>(context), IJobRequestRepository
{
    public Task<JobRequest?> GetWithDetailsAsync(int id, CancellationToken ct = default)
        => Set.Include(x => x.Governorates).Include(x => x.Images).Include(x => x.Offers)
            .AsSplitQuery().FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<PagedResult<JobRequest>> GetByCustomerAsync(int customerId, int page, int pageSize, CancellationToken ct = default)
        => PageAsync(Set.Where(x => x.CustomerId == customerId), page, pageSize, ct);

    public Task<PagedResult<JobRequest>> GetAvailableAsync(IReadOnlyCollection<int> governorateIds, int userId,
        int? categoryId, int page, int pageSize, CancellationToken ct = default)
        => PageAsync(Set.Where(x => x.Status == JobRequestStatus.Open && x.ExpiresAt > DateTime.UtcNow
                && x.CustomerId != userId
                && (categoryId == null || x.CategoryId == categoryId)
                && x.Governorates.Any(g => governorateIds.Contains(g.GovernorateId))), page, pageSize, ct);

    private static async Task<PagedResult<JobRequest>> PageAsync(IQueryable<JobRequest> query, int page, int size, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var items = await query.AsNoTracking().Include(x => x.Governorates).Include(x => x.Images)
            .OrderByDescending(x => x.Id).Skip((page - 1) * size).Take(size).AsSplitQuery().ToListAsync(ct);
        return new PagedResult<JobRequest>(items, total, page, size);
    }
}