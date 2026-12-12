
using Shoghlly.Domain.Entities.Chat;

namespace Shoghlly.Application.Interfaces;

public interface IConversationRepository : IRepository<Conversation>
{
    Task<List<Conversation>> GetForAsync(int userId, IReadOnlyCollection<int> providerIds, CancellationToken ct = default);
    Task<List<Message>> GetMessagesAsync(int conversationId, int? beforeId, int take, CancellationToken ct = default);
    Task MarkReadAsync(int conversationId, int readerId, CancellationToken ct = default);
}