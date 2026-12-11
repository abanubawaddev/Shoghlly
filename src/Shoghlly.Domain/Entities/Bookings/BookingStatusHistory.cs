using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Domain.Entities.Bookings;

public class BookingStatusHistory : BaseEntity
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public BookingStatus? OldStatus { get; set; }
    public BookingStatus NewStatus { get; set; }

    public int ChangedById { get; set; }
    public User ChangedBy { get; set; } = null!;

    public string? Reason { get; set; }
}
