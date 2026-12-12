namespace Shoghlly.Application.DTOs.Offers;

public class CreateOfferDto
{
    public int ProviderId { get; init; }
    public decimal Price { get; init; }
    public string Description { get; init; } = "";
    public int? DurationDays { get; init; }
    public DateTime? ProposedDate { get; init; }
}
