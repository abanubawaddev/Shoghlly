using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Chat;

namespace Shoghlly.Application.Services.Interfaces;

public interface IChatService
{
    Task<ConversationDto> StartAsync(StartConversationDto dto, CancellationToken ct);
    Task<List<ConversationDto>> GetMineAsync(CancellationToken ct);
    Task<List<MessageDto>> GetMessagesAsync(int conversationId, int? beforeId, int take, CancellationToken ct);
    Task<MessageDto> SendAsync(int conversationId, SendMessageDto dto, FileUpload? file, CancellationToken ct);
}