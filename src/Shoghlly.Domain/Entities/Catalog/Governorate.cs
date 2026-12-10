using Shoghlly.Domain.Common;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Catalog;

public class Governorate : BaseEntity
{
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;

    
    public bool IsActive { get; set; } = true;

    public ICollection<City> Cities { get; set; } = new List<City>();
}