using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Providers;

public class PortfolioImage : BaseEntity
{
    public int PortfolioItemId { get; set; }
    public PortfolioItem PortfolioItem { get; set; } = null!;

    public string ImageUrl { get; set; } = string.Empty;
}