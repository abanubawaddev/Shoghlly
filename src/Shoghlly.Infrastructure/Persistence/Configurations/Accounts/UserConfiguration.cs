using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.FullName).IsRequired().HasMaxLength(150);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.Property(u => u.Phone).HasMaxLength(20);
        builder.Property(u => u.PhotoUrl).HasMaxLength(500);
        builder.Property(u => u.PreferredLanguage).IsRequired().HasMaxLength(5).HasDefaultValue("ar");
        builder.Property(u => u.PasswordHash).HasMaxLength(500);

        builder.HasIndex(u => u.Email).IsUnique();
    }
}