using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Providers;

public class ProviderDto
{
    public int Id { get; set; }
    public ProviderType Type { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? Bio { get; set; }

    public int CityId { get; set; }
    public string CityNameAr { get; set; } = string.Empty;
    public string CityNameEn { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public bool IsVerified { get; set; }
    public bool IsAvailableNow { get; set; }

    // Company profiles only
    public string? CommercialRegNo { get; set; }
    public string? Address { get; set; }
    public string? LogoUrl { get; set; }

    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }

    // Cities the provider works in
    public List<int> AreaCityIds { get; set; } = new();

    // Filled only by GET /api/providers/{id}
    public List<PortfolioItemDto> PortfolioItems { get; set; } = new();
}