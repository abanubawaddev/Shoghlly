using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Offers;

public class OfferDto
{
    public int Id { get; init; }
    public int ProviderId { get; init; }
    public int? JobRequestId { get; init; }
    public int? ConversationId { get; init; }
    public decimal Price { get; init; }
    public string Description { get; init; } = "";
    public int? DurationDays { get; init; }
    public DateTime? ProposedDate { get; init; }
    public OfferStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
}