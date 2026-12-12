using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.Property(r => r.Name).IsRequired().HasMaxLength(50);

        builder.HasIndex(r => r.Name).IsUnique();
    }
}