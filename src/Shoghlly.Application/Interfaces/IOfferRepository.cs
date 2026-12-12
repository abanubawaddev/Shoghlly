using Shoghlly.Domain.Entities.Requests;

namespace Shoghlly.Application.Interfaces;

public interface IOfferRepository : IRepository<Offer>
{
    Task<Offer?> GetWithParentsAsync(int id, CancellationToken ct = default);
    Task<List<Offer>> GetForRequestAsync(int jobRequestId, CancellationToken ct = default);
    Task<List<Offer>> GetForProvidersAsync(IReadOnlyCollection<int> providerIds, CancellationToken ct = default);
}
