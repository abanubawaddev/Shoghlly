using Microsoft.EntityFrameworkCore;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities;
using Shoghlly.Domain.Entities.Chat;

using Shoghlly.Infrastructure.Persistence;


namespace Shoghlly.Infrastructure.Repositories;

public class ConversationRepository(AppDbContext context) : Repository<Conversation>(context), IConversationRepository
{
    public Task<List<Conversation>> GetForAsync(int userId, IReadOnlyCollection<int> providerIds, CancellationToken ct = default)
        => Set.AsNoTracking().Where(x => x.CustomerId == userId || providerIds.Contains(x.ProviderId))
            .OrderByDescending(x => x.Messages.Max(m => (DateTime?)m.CreatedAt) ?? x.CreatedAt).ToListAsync(ct);

    public async Task<List<Message>> GetMessagesAsync(int conversationId, int? beforeId, int take, CancellationToken ct = default)
    {
        var list = await Context.Set<Message>().AsNoTracking().Include(m => m.Offer)
            .Where(m => m.ConversationId == conversationId && (beforeId == null || m.Id < beforeId))
            .OrderByDescending(m => m.Id).Take(take).ToListAsync(ct);
        list.Reverse();
        return list;
    }

    public Task MarkReadAsync(int conversationId, int readerId, CancellationToken ct = default)
        => Context.Set<Message>()
            .Where(m => m.ConversationId == conversationId && m.SenderId != readerId && m.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.ReadAt, DateTime.UtcNow), ct);
}
