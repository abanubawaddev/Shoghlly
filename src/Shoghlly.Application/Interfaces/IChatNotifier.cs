using Shoghlly.Application.DTOs.Chat;

namespace Shoghlly.Application.Interfaces;

public interface IChatNotifier
{
    Task MessageSentAsync(IEnumerable<int> userIds, MessageDto message, CancellationToken ct = default);
}