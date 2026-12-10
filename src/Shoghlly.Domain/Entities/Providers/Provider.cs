using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Domain.Entities.Providers;

public class Provider : BaseEntity
{
    public int OwnerUserId { get; set; }
    public User Owner { get; set; } = null!;

    public ProviderType Type { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? Bio { get; set; }

   
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public bool IsVerified { get; set; }
    public bool IsAvailableNow { get; set; }


    public string? CommercialRegNo { get; set; }
    public string? Address { get; set; }
    public string? LogoUrl { get; set; }

    
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }

    public ICollection<ProviderArea> Areas { get; set; } = new List<ProviderArea>();
    public ICollection<PortfolioItem> PortfolioItems { get; set; } = new List<PortfolioItem>();
    public ICollection<ServiceListing> Listings { get; set; } = new List<ServiceListing>();
}