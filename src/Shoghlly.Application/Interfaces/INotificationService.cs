namespace Shoghlly.Application.Interfaces;

public interface INotificationService
{
    Task SendAsync(
        int userId,
        string type,
        string titleAr,
        string titleEn,
        string bodyAr,
        string bodyEn,
        string? targetUrl = null,
        CancellationToken ct = default);
}