using Shoghlly.Domain.Common;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Catalog;


public class Category : BaseEntity
{
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public ICollection<Category> Children { get; set; } = new List<Category>();

    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ServiceListing> Listings { get; set; } = new List<ServiceListing>();
}