using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Search;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class SearchService(ISearchRepository repository) : ISearchService
{
    public async Task<PagedResult<ListingSearchResultDto>> SearchAsync(ListingSearchDto filter, CancellationToken ct)
    {
        if (filter.Latitude.HasValue != filter.Longitude.HasValue)
            throw new DomainException("Send both latitude and longitude.");
        if (filter.MinPrice > filter.MaxPrice)
            throw new DomainException("Min price is greater than max price.");

        var page = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 50);
        var result = await repository.SearchAsync(filter, page, pageSize, ct);

        if (filter is { Latitude: double lat, Longitude: double lng })
            foreach (var item in result.Items)
                if (item is { Latitude: double itemLat, Longitude: double itemLng })
                    item.DistanceKm = Math.Round(DistanceKm(lat, lng, itemLat, itemLng), 1);

        return result;
    }

 
    private static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
    {
        static double Rad(double d) => d * Math.PI / 180;
        var a = Math.Pow(Math.Sin(Rad(lat2 - lat1) / 2), 2)
                + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Pow(Math.Sin(Rad(lng2 - lng1) / 2), 2);
        return 6371 * 2 * Math.Asin(Math.Sqrt(a));
    }
}
