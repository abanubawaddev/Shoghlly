using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Accounts;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public static class RoleNames
{
    public const string Customer = "Customer";
    public const string Provider = "Provider";
    public const string Support = "Support";
    public const string Admin = "Admin";

    public const string SupportOrAdmin = $"{Support},{Admin}";

    public static readonly string[] All = [Customer, Provider, Support, Admin];
}