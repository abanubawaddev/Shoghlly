using Shoghlly.Application.Common;
using Shoghlly.Domain.Entities.Reviews;

namespace Shoghlly.Application.Interfaces;

public record ProviderRatingSummary(int ProviderId, double AverageRating, int ReviewCount);

public interface IReviewRepository : IRepository<Review>
{
    Task<Review?> GetDetailsAsync(int id, CancellationToken ct = default);

    // Visible reviews that customers wrote about one provider, newest first.
    Task<PagedResult<Review>> GetForProviderAsync(int providerId, int page, int pageSize, CancellationToken ct = default);

    Task<List<Review>> GetForBookingAsync(int bookingId, CancellationToken ct = default);

    // Average rating and count per provider. Providers without reviews are missing from the result.
    // Search and profile pages in the other modules can call this too.
    Task<Dictionary<int, ProviderRatingSummary>> GetProviderRatingsAsync(
        IReadOnlyCollection<int> providerIds, CancellationToken ct = default);
}
