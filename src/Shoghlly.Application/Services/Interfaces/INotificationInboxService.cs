using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Notifications;

namespace Shoghlly.Application.Services.Interfaces;

// The current user's notifications. Sending is INotificationService (shared).
public interface INotificationInboxService
{
    Task<PagedResult<NotificationDto>> GetMineAsync(bool unreadOnly, int page, int pageSize, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(CancellationToken ct = default);
    Task MarkAsReadAsync(int id, CancellationToken ct = default);
    Task<int> MarkAllAsReadAsync(CancellationToken ct = default);
}
