using Microsoft.AspNetCore.SignalR;
using Shoghlly.API.Hubs;
using Shoghlly.Application.DTOs.Chat;
using Shoghlly.Application.Interfaces;

namespace Shoghlly.API.Services;

public class SignalRChatNotifier(IHubContext<ChatHub> hub) : IChatNotifier
{
    public Task MessageSentAsync(IEnumerable<int> userIds, MessageDto message, CancellationToken ct = default)
        => hub.Clients.Users(userIds.Select(id => id.ToString()).ToList()).SendAsync("ReceiveMessage", message, ct);
}
