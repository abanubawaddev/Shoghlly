using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Bookings;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Domain.Entities.Reviews;

public class Review : BaseEntity
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public int ReviewerId { get; set; }
    public User Reviewer { get; set; } = null!;

    public ReviewDirection Direction { get; set; }

    // 1 to 5
    public byte OverallRating { get; set; }
    public string? Comment { get; set; }

    // Lets an admin hide a review without deleting it.
    public bool IsHidden { get; set; }
}
