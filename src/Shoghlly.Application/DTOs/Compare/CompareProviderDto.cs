namespace Shoghlly.Application.DTOs.Compare;

public class CompareProviderDto
{
    public int ProviderId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? Bio { get; set; }

    public int CityId { get; set; }
    public string? CityNameAr { get; set; }
    public string? CityNameEn { get; set; }

    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public int CompletedBookings { get; set; }

    public int ActiveListings { get; set; }
    // Lowest listed price among active listings that show a price. Null when none does.
    public decimal? LowestPrice { get; set; }
}
