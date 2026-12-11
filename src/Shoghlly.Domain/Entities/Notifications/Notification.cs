using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Domain.Entities.Notifications;

public class Notification : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // For example "booking.created". The client can use it to pick an icon.
    public string Type { get; set; } = string.Empty;

    public string TitleAr { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string BodyAr { get; set; } = string.Empty;
    public string BodyEn { get; set; } = string.Empty;

    public string? TargetUrl { get; set; }
    public DateTime? ReadAt { get; set; }
}
