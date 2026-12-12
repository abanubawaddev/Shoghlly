using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Domain.Entities.Support;

// A report targets exactly one thing: a listing or a user.
public class Report : BaseEntity
{
    public int ReporterId { get; set; }
    public User Reporter { get; set; } = null!;

    public int? ListingId { get; set; }
    public ServiceListing? Listing { get; set; }

    public int? ReportedUserId { get; set; }
    public User? ReportedUser { get; set; }

    public string Reason { get; set; } = string.Empty;
    public CaseStatus Status { get; set; } = CaseStatus.Open;

    public int? HandledById { get; set; }
    public User? HandledBy { get; set; }
}
