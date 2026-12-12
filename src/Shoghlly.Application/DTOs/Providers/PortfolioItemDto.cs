using static System.Net.Mime.MediaTypeNames;

using Shoghlly.Application.DTOs.Providers;

public class PortfolioImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
}

public class PortfolioItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PortfolioImageDto> Images { get; set; } = new();
}