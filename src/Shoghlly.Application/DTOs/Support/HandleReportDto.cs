using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Support;

public class HandleReportDto
{
    // InReview, Resolved or Rejected.
    public CaseStatus Status { get; set; }
}
