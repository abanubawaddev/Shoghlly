using Shoghlly.Application.Interfaces;
using System.Data;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByExternalLoginAsync(string loginProvider, string providerKey, CancellationToken ct = default);
    Task<User?> GetWithRolesAsync(int id, CancellationToken ct = default);

    Task<Role?> GetRoleByNameAsync(string roleName, CancellationToken ct = default);
}