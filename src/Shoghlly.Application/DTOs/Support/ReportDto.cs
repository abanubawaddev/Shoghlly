using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Support;

public class ReportDto
{
    public int Id { get; set; }
    public int ReporterId { get; set; }
    public int? ListingId { get; set; }
    public int? ReportedUserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public CaseStatus Status { get; set; }
    public int? HandledById { get; set; }
    public DateTime CreatedAt { get; set; }
}
