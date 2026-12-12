namespace Shoghlly.Application.DTOs.Bookings;

public class CreateBookingDto
{
    public int OfferId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public int CityId { get; set; }
    public string AddressText { get; set; } = string.Empty;
}
