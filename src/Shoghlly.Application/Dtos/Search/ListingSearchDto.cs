using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Search;

public class ListingSearchDto
{
    public string? Text { get; init; }
    public int? CategoryId { get; init; }
    public int? GovernorateId { get; init; }
    public int? CityId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public decimal? MinRating { get; init; }
    public bool? VerifiedOnly { get; init; }
    public bool? AvailableNow { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public double? RadiusKm { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public class ListingSearchResultDto
{
    public int ListingId { get; init; }
    public string Title { get; init; } = "";
    public int ProviderId { get; init; }
    public string ProviderName { get; init; } = "";
    public int CategoryId { get; init; }
    public PricingType PricingType { get; init; }
    public decimal? Price { get; init; }
    public PriceUnit? Unit { get; init; }
    public decimal AverageRating { get; init; }
    public int ReviewCount { get; init; }
    public bool IsVerified { get; init; }
    public bool IsAvailableNow { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public double? DistanceKm { get; set; }
    public string? ImageUrl { get; init; }
}
