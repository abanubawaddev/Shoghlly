using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Entities.Reviews;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Domain.Entities.Bookings;

public class Booking : BaseEntity
{
    public int OfferId { get; set; }
    public Offer Offer { get; set; } = null!;

    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public int ProviderId { get; set; }
    public Provider Provider { get; set; } = null!;

    public decimal AgreedPrice { get; set; }
    public DateTime ScheduledAt { get; set; }

    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public string AddressText { get; set; } = string.Empty;

    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    // Snapshot taken when the booking is created. Zero until online payment is added.
    public decimal CommissionRate { get; set; }
    public decimal CommissionAmount { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Agreed;

    // Set when the provider says the work is done.
    public DateTime? CompletedAt { get; set; }

    // Set when the customer confirms. The booking becomes Completed at this moment.
    public DateTime? CustomerConfirmedAt { get; set; }

    public ICollection<BookingStatusHistory> StatusHistory { get; set; } = new List<BookingStatusHistory>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();

    // True while the provider has finished and the customer has not confirmed yet.
    public bool AwaitingCustomerConfirmation => Status == BookingStatus.InProgress && CompletedAt is not null;

    public void Start()
    {
        if (Status != BookingStatus.Agreed)
            throw new DomainException("Only an agreed booking can be started.");

        Status = BookingStatus.InProgress;
    }

    public void MarkCompleted(DateTime now)
    {
        if (Status != BookingStatus.InProgress)
            throw new DomainException("Only a booking in progress can be marked as completed.");

        if (CompletedAt is not null)
            throw new DomainException("This booking is already marked as completed.");

        CompletedAt = now;
    }

    public void Confirm(DateTime now)
    {
        if (Status != BookingStatus.InProgress || CompletedAt is null)
            throw new DomainException("The provider has not marked this booking as completed yet.");

        Status = BookingStatus.Completed;
        CustomerConfirmedAt = now;
    }

    public void Cancel()
    {
        if (Status != BookingStatus.Agreed)
            throw new DomainException("Only an agreed booking can be cancelled.");

        Status = BookingStatus.Cancelled;
    }
}
