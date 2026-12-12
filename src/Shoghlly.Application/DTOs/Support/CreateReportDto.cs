namespace Shoghlly.Application.DTOs.Support;

// Send either ListingId or ReportedUserId, not both.
public class CreateReportDto
{
    public int? ListingId { get; set; }
    public int? ReportedUserId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
