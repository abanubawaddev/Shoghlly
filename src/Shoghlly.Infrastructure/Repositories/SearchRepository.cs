using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Search;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Enums;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class SearchRepository(AppDbContext db) : ISearchRepository
{
    private const double KmPerDegree = 111.0;

    public async Task<PagedResult<ListingSearchResultDto>> SearchAsync(ListingSearchDto f, int page, int pageSize,
        CancellationToken ct = default)
    {
        var query = db.Set<ServiceListing>().AsNoTracking().Where(l => l.Status == ListingStatus.Active);

        if (!string.IsNullOrWhiteSpace(f.Text))
        {
            var text = f.Text.Trim();
            query = query.Where(l => l.Title.Contains(text) || l.Description.Contains(text)
                                     || l.Provider.DisplayName.Contains(text));
        }
        if (f.CategoryId is int categoryId)
            query = query.Where(l => l.CategoryId == categoryId || l.Category.ParentId == categoryId);
        if (f.GovernorateId is int governorateId)
            query = query.Where(l => l.Provider.City.GovernorateId == governorateId
                                     || l.Provider.Areas.Any(a => a.City.GovernorateId == governorateId));
        if (f.CityId is int cityId)
            query = query.Where(l => l.Provider.CityId == cityId || l.Provider.Areas.Any(a => a.CityId == cityId));
        if (f.MinPrice is decimal minPrice)
            query = query.Where(l => l.Price != null && l.Price >= minPrice);
        if (f.MaxPrice is decimal maxPrice)
            query = query.Where(l => l.Price != null && l.Price <= maxPrice);
        if (f.MinRating is decimal minRating)
            query = query.Where(l => l.Provider.AverageRating >= minRating);
        if (f.VerifiedOnly == true)
            query = query.Where(l => l.Provider.IsVerified);
        if (f.AvailableNow == true)
            query = query.Where(l => l.Provider.IsAvailableNow);

        var byDistance = f is { Latitude: not null, Longitude: not null };
        if (byDistance)
        {
            var lat = f.Latitude!.Value;
            var lng = f.Longitude!.Value;
            var kmPerLng = KmPerDegree * Math.Cos(lat * Math.PI / 180);
            var radius = f.RadiusKm ?? 25;

            query = query.Where(l => l.Provider.Latitude != null && l.Provider.Longitude != null
                && ((l.Provider.Latitude.Value - lat) * KmPerDegree) * ((l.Provider.Latitude.Value - lat) * KmPerDegree)
                 + ((l.Provider.Longitude.Value - lng) * kmPerLng) * ((l.Provider.Longitude.Value - lng) * kmPerLng)
                   <= radius * radius);

            query = query.OrderBy(l =>
                ((l.Provider.Latitude!.Value - lat) * KmPerDegree) * ((l.Provider.Latitude.Value - lat) * KmPerDegree)
              + ((l.Provider.Longitude!.Value - lng) * kmPerLng) * ((l.Provider.Longitude.Value - lng) * kmPerLng));
        }
        else
        {
            query = query.OrderByDescending(l => l.Provider.AverageRating).ThenByDescending(l => l.Id);
        }

        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(l => new ListingSearchResultDto
            {
                ListingId = l.Id,
                Title = l.Title,
                ProviderId = l.ProviderId,
                ProviderName = l.Provider.DisplayName,
                CategoryId = l.CategoryId,
                PricingType = l.PricingType,
                Price = l.Price,
                Unit = l.Unit,
                AverageRating = l.Provider.AverageRating,
                ReviewCount = l.Provider.ReviewCount,
                IsVerified = l.Provider.IsVerified,
                IsAvailableNow = l.Provider.IsAvailableNow,
                Latitude = l.Provider.Latitude,
                Longitude = l.Provider.Longitude,
                ImageUrl = l.Images.OrderBy(i => i.SortOrder).Select(i => i.ImageUrl).FirstOrDefault()
            }).ToListAsync(ct);

        return new PagedResult<ListingSearchResultDto>(items, total, page, pageSize);
    }
}
