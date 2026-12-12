using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Domain.Entities.Accounts;

public class UserRole
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}