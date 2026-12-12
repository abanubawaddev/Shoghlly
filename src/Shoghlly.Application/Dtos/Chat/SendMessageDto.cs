using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Chat;

public class SendMessageDto
{
    public MessageType Type { get; init; } = MessageType.Text;
    public string? Body { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
}