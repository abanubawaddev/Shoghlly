using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Bookings;

public class BookingDto
{
    public int Id { get; set; }
    public int OfferId { get; set; }

    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }

    public int ProviderId { get; set; }
    public string? ProviderName { get; set; }

    public decimal AgreedPrice { get; set; }
    public DateTime ScheduledAt { get; set; }
    public int CityId { get; set; }
    public string AddressText { get; set; } = string.Empty;

    public PaymentMethod PaymentMethod { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal CommissionAmount { get; set; }

    public BookingStatus Status { get; set; }
    public bool AwaitingCustomerConfirmation { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CustomerConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
