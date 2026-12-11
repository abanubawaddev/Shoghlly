using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Notifications;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Notifications;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

// Sends notifications for every module (INotificationService) and serves the inbox of the current user.
public class NotificationService(
    IRepository<Notification> notifications,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser) : INotificationService, INotificationInboxService
{
    public async Task SendAsync(
        int userId,
        string type,
        string titleAr,
        string titleEn,
        string bodyAr,
        string bodyEn,
        string? targetUrl = null,
        CancellationToken ct = default)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            TitleAr = titleAr,
            TitleEn = titleEn,
            BodyAr = bodyAr,
            BodyEn = bodyEn,
            TargetUrl = targetUrl,
            CreatedBy = currentUser.UserId
        };

        await notifications.AddAsync(notification, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<NotificationDto>> GetMineAsync(
        bool unreadOnly, int page, int pageSize, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        // IRepository has no paging, so this pages in memory. Add a paged query to a
        // notification repository if the inbox grows large.
        var mine = await notifications.ListAsync(n => n.UserId == userId && (!unreadOnly || n.ReadAt == null), ct);
        var ordered = mine.OrderByDescending(n => n.CreatedAt).ToList();
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).Select(ToDto).ToList();

        return new PagedResult<NotificationDto>(items, ordered.Count, page, pageSize);
    }

    public async Task<int> GetUnreadCountAsync(CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        return await notifications.CountAsync(n => n.UserId == userId && n.ReadAt == null, ct);
    }

    public async Task MarkAsReadAsync(int id, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        var notification = await notifications.GetByIdAsync(id, ct);

        // Someone else's notification looks the same as a missing one.
        if (notification is null || notification.UserId != userId)
            throw new NotFoundException("Notification", id);

        if (notification.ReadAt is not null)
            return;

        notification.ReadAt = DateTime.UtcNow;
        notifications.Update(notification);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<int> MarkAllAsReadAsync(CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        var unread = await notifications.ListAsync(n => n.UserId == userId && n.ReadAt == null, ct);
        if (unread.Count == 0)
            return 0;

        var now = DateTime.UtcNow;
        foreach (var notification in unread)
        {
            notification.ReadAt = now;
            notifications.Update(notification);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return unread.Count;
    }

    private static NotificationDto ToDto(Notification n) => new()
    {
        Id = n.Id,
        Type = n.Type,
        TitleAr = n.TitleAr,
        TitleEn = n.TitleEn,
        BodyAr = n.BodyAr,
        BodyEn = n.BodyEn,
        TargetUrl = n.TargetUrl,
        IsRead = n.ReadAt is not null,
        ReadAt = n.ReadAt,
        CreatedAt = n.CreatedAt
    };
}
