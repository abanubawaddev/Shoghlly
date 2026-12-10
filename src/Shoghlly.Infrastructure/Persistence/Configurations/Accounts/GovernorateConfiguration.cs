using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class GovernorateConfiguration : IEntityTypeConfiguration<Governorate>
{
    public void Configure(EntityTypeBuilder<Governorate> builder)
    {
        builder.Property(g => g.NameAr).IsRequired().HasMaxLength(100);
        builder.Property(g => g.NameEn).IsRequired().HasMaxLength(100);

        builder.HasIndex(g => g.NameAr).IsUnique();
        builder.HasIndex(g => g.NameEn).IsUnique();
    }
}