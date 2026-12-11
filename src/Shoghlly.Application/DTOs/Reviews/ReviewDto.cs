using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Reviews;

public class ReviewDto
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int ReviewerId { get; set; }
    public string? ReviewerName { get; set; }
    public ReviewDirection Direction { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
