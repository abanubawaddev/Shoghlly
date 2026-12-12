namespace Shoghlly.Application.DTOs.Offers;

public class UpdateOfferDto
{
    public decimal Price { get; init; }
    public string Description { get; init; } = "";
    public int? DurationDays { get; init; }
    public DateTime? ProposedDate { get; init; }
}

public class AcceptOfferDto
{
    public DateTime ScheduledAt { get; init; }
    public int CityId { get; init; }
    public string AddressText { get; init; } = "";
    public bool PayOnline { get; init; }
}