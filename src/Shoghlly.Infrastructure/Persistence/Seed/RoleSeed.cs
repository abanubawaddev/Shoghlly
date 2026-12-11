using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shoghlly.Infrastructure.Persistence;
using System.Data;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Infrastructure.Persistence.Seed;

public class RoleSeed(IConfiguration configuration) : ISeeder
{
    public int Order => 1;

    public async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        var roles = db.Set<Role>();
        var existing = await roles.Select(r => r.Name).ToListAsync(ct);

        foreach (var name in RoleNames.All.Where(n => !existing.Contains(n)))
            roles.Add(new Role { Name = name });

        await db.SaveChangesAsync(ct);

        await SeedAdminAsync(db, ct);
    }

   
    private async Task SeedAdminAsync(AppDbContext db, CancellationToken ct)
    {
        var email = configuration["Seed:AdminEmail"]?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email))
            return;

        var admin = await db.Set<User>()
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Email == email, ct);

        if (admin is null)
        {
            admin = new User { FullName = "Administrator", Email = email };
            db.Set<User>().Add(admin);
        }

        var adminRole = await db.Set<Role>().FirstAsync(r => r.Name == RoleNames.Admin, ct);

        if (admin.UserRoles.All(ur => ur.RoleId != adminRole.Id))
            admin.UserRoles.Add(new UserRole { RoleId = adminRole.Id });

        await db.SaveChangesAsync(ct);
    }
}