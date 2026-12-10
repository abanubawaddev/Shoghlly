using Shoghlly.Domain.Common;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Accounts;

public class ExternalLogin : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    
    public string LoginProvider { get; set; } = string.Empty;

    
    public string ProviderKey { get; set; } = string.Empty;
}