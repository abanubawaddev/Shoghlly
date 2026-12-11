using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.JobRequests;

public class JobRequestDto
{
    public int Id { get; init; }
    public int CustomerId { get; init; }
    public int CategoryId { get; init; }
    public int CityId { get; init; }
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public decimal? Budget { get; init; }
    public DateTime? PreferredDate { get; init; }
    public JobRequestStatus Status { get; init; }
    public DateTime ExpiresAt { get; init; }
    public DateTime CreatedAt { get; init; }
    public List<int> GovernorateIds { get; init; } = [];
    public List<string> ImageUrls { get; init; } = [];
}
