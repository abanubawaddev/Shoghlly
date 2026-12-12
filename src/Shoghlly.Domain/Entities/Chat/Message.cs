using Shoghlly.Domain.Common;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Entities.Requests;
namespace Shoghlly.Domain.Entities.Chat;

public class Message : BaseEntity
{
    public int ConversationId { get; set; }
    public int SenderId { get; set; }
    public MessageType Type { get; set; }
    public string? Body { get; set; }
    public string? MediaUrl { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int? OfferId { get; set; }
    public Offer? Offer { get; set; }
    public DateTime? ReadAt { get; set; }
}