using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Providers;

public class PortfolioItem : BaseEntity
{
    public int ProviderId { get; set; }
    public Provider Provider { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<PortfolioImage> Images { get; set; } = new List<PortfolioImage>();
}