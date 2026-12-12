using Shoghlly.Application.DTOs.Compare;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class CompareService(
    IRepository<Provider> providers,
    IRepository<City> cities,
    IRepository<ServiceListing> listings,
    IReviewRepository reviews,
    IBookingRepository bookings) : ICompareService
{
    private const int MinProviders = 2;
    private const int MaxProviders = 3;

    public async Task<IReadOnlyList<CompareProviderDto>> CompareAsync(
        IReadOnlyCollection<int> providerIds, CancellationToken ct = default)
    {
        var ids = providerIds.Distinct().ToList();
        if (ids.Count < MinProviders || ids.Count > MaxProviders)
            throw new DomainException($"Choose between {MinProviders} and {MaxProviders} providers to compare.");

        var found = await providers.ListAsync(p => ids.Contains(p.Id), ct);
        if (found.Count != ids.Count)
            throw new NotFoundException("One or more of the selected providers were not found.");

        var cityIds = found.Select(p => p.CityId).Distinct().ToList();
        var cityList = await cities.ListAsync(c => cityIds.Contains(c.Id), ct);

        var activeListings = await listings.ListAsync(
            l => ids.Contains(l.ProviderId) && l.Status == ListingStatus.Active, ct);

        var ratings = await reviews.GetProviderRatingsAsync(ids, ct);
        var completed = await bookings.GetCompletedCountsAsync(ids, ct);

        // Keep the order the caller asked for, so the columns on screen do not jump around.
        var result = new List<CompareProviderDto>();
        foreach (var id in ids)
        {
            var provider = found.First(p => p.Id == id);
            var city = cityList.FirstOrDefault(c => c.Id == provider.CityId);
            var providerListings = activeListings.Where(l => l.ProviderId == id).ToList();
            var prices = providerListings.Where(l => l.Price.HasValue).Select(l => l.Price!.Value).ToList();

            result.Add(new CompareProviderDto
            {
                ProviderId = provider.Id,
                DisplayName = provider.DisplayName,
                Bio = provider.Bio,
                CityId = provider.CityId,
                CityNameAr = city?.NameAr,
                CityNameEn = city?.NameEn,
                AverageRating = ratings.TryGetValue(id, out var rating) ? Math.Round(rating.AverageRating, 1) : 0,
                ReviewCount = ratings.TryGetValue(id, out var rating2) ? rating2.ReviewCount : 0,
                CompletedBookings = completed.TryGetValue(id, out var count) ? count : 0,
                ActiveListings = providerListings.Count,
                LowestPrice = prices.Count > 0 ? prices.Min() : null
            });
        }

        return result;
    }
}
