using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Chat;

public class MessageDto
{
    public int Id { get; init; }
    public int ConversationId { get; init; }
    public int SenderId { get; init; }
    public MessageType Type { get; init; }
    public string? Body { get; init; }
    public string? MediaUrl { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public Offers.OfferDto? Offer { get; init; }
    public DateTime? ReadAt { get; init; }
    public DateTime CreatedAt { get; init; }
}