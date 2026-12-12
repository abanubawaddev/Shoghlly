using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class OfferRepository(AppDbContext context) : Repository<Offer>(context), IOfferRepository
{
    public Task<Offer?> GetWithParentsAsync(int id, CancellationToken ct = default)
        => Set.Include(x => x.JobRequest).Include(x => x.Conversation).FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Offer>> GetForRequestAsync(int jobRequestId, CancellationToken ct = default)
        => Set.AsNoTracking().Where(x => x.JobRequestId == jobRequestId).OrderBy(x => x.Price).ToListAsync(ct);

    public Task<List<Offer>> GetForProvidersAsync(IReadOnlyCollection<int> providerIds, CancellationToken ct = default)
        => Set.AsNoTracking().Where(x => providerIds.Contains(x.ProviderId)).OrderByDescending(x => x.Id).ToListAsync(ct);
}