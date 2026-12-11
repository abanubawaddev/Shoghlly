using Microsoft.EntityFrameworkCore;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Infrastructure.Repositories;
using System.Data;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    
    private IQueryable<User> UsersWithRoles() => Context.Set<User>()
        .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
        .Include(u => u.ExternalLogins)
        .AsSplitQuery();

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();

        return await UsersWithRoles().FirstOrDefaultAsync(u => u.Email == normalized, ct);
    }

    public async Task<User?> GetByExternalLoginAsync(string loginProvider, string providerKey, CancellationToken ct = default)
        => await UsersWithRoles().FirstOrDefaultAsync(
            u => u.ExternalLogins.Any(l => l.LoginProvider == loginProvider && l.ProviderKey == providerKey), ct);

    public async Task<User?> GetWithRolesAsync(int id, CancellationToken ct = default)
        => await UsersWithRoles().FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<Role?> GetRoleByNameAsync(string roleName, CancellationToken ct = default)
        => await Context.Set<Role>().FirstOrDefaultAsync(r => r.Name == roleName, ct);
}