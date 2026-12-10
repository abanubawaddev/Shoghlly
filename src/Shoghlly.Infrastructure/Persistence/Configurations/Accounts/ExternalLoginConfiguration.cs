using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class ExternalLoginConfiguration : IEntityTypeConfiguration<ExternalLogin>
{
    public void Configure(EntityTypeBuilder<ExternalLogin> builder)
    {
        builder.Property(l => l.LoginProvider).IsRequired().HasMaxLength(50);
        builder.Property(l => l.ProviderKey).IsRequired().HasMaxLength(200);

        builder.HasIndex(l => new { l.LoginProvider, l.ProviderKey }).IsUnique();

        builder.HasOne(l => l.User)
            .WithMany(u => u.ExternalLogins)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}