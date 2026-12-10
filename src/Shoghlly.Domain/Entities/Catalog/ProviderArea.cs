using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Domain.Entities.Catalog;

public class ProviderArea
{
    public int ProviderId { get; set; }
    public Provider Provider { get; set; } = null!;

    public int CityId { get; set; }
    public City City { get; set; } = null!;
}