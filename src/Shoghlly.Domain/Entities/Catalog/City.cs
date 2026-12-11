using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Catalog;

public class City : BaseEntity
{
    public int GovernorateId { get; set; }
    public Governorate Governorate { get; set; } = null!;

    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
}