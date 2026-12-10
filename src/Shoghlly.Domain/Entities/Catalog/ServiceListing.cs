using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Domain.Entities.Catalog;

public class ServiceListing : BaseEntity
{
    public int ProviderId { get; set; }
    public Provider Provider { get; set; } = null!;

   
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public PricingType PricingType { get; set; }
    public decimal? Price { get; set; }   
    public PriceUnit? Unit { get; set; } 

    public ListingStatus Status { get; set; } = ListingStatus.Active;

    public ICollection<ListingImage> Images { get; set; } = new List<ListingImage>();
}