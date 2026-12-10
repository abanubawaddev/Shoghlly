using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Catalog;

public class ListingImage : BaseEntity
{
    public int ListingId { get; set; }
    public ServiceListing Listing { get; set; } = null!;

    public string ImageUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}