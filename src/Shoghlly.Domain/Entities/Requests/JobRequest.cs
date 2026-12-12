using Shoghlly.Domain.Common;
using Shoghlly.Domain.Enums;
namespace Shoghlly.Domain.Entities.Requests;

public class JobRequest : BaseEntity
{
    public int CustomerId { get; set; }
    public int CategoryId { get; set; }
    public int CityId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal? Budget { get; set; }
    public DateTime? PreferredDate { get; set; }
    public JobRequestStatus Status { get; set; } = JobRequestStatus.Open;
    public DateTime ExpiresAt { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public List<JobRequestGovernorate> Governorates { get; set; } = [];
    public List<JobRequestImage> Images { get; set; } = [];
    public List<Offer> Offers { get; set; } = [];

    public bool IsOpen => Status == JobRequestStatus.Open && ExpiresAt > DateTime.UtcNow;
}