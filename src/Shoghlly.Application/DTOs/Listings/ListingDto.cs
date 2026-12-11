using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Listings;

public class ListingImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class ListingDto
{
    public int Id { get; set; }

    public int ProviderId { get; set; }
    public string ProviderDisplayName { get; set; } = string.Empty;
    public bool ProviderIsVerified { get; set; }
    public decimal ProviderAverageRating { get; set; }

    public int CategoryId { get; set; }
    public string CategoryNameAr { get; set; } = string.Empty;
    public string CategoryNameEn { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public PricingType PricingType { get; set; }
    public decimal? Price { get; set; }
    public PriceUnit? Unit { get; set; }

    public ListingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<ListingImageDto> Images { get; set; } = new();
}