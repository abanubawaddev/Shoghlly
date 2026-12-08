
namespace Shoghlly.Domain.Common;

public abstract class BaseEntity : ISoftDeletable
{
    public int Id { get; set; }

    // Create
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedBy { get; set; }

    // Delete (soft): the row stays in the database and is hidden from queries
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }
}