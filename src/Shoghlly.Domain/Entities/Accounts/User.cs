using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Domain.Entities.Accounts;

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty; 
    public string? Phone { get; set; }
    public string? PhotoUrl { get; set; }
    public string PreferredLanguage { get; set; } = "ar";
    public bool IsActive { get; set; } = true;

    public string? PasswordHash { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<ExternalLogin> ExternalLogins { get; set; } = new List<ExternalLogin>();

   
    public ICollection<Provider> Providers { get; set; } = new List<Provider>();
}