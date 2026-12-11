namespace Shoghlly.Application.DTOs.Chat;

public class ConversationDto
{
    public int Id { get; init; }
    public int CustomerId { get; init; }
    public int ProviderId { get; init; }
    public int? ListingId { get; init; }
    public int? JobRequestId { get; init; }
    public DateTime CreatedAt { get; init; }
}

public class StartConversationDto
{
    public int ProviderId { get; init; }
    public int? ListingId { get; init; }
    public int? JobRequestId { get; init; }
}