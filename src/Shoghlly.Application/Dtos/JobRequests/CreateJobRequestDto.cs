namespace Shoghlly.Application.DTOs.JobRequests;

public class CreateJobRequestDto
{
    public int CategoryId { get; init; }
    public int CityId { get; init; }
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public decimal? Budget { get; init; }
    public DateTime? PreferredDate { get; init; }
    public List<int> GovernorateIds { get; init; } = [];
}