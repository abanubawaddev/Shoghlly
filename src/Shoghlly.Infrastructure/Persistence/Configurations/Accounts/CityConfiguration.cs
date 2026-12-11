using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(c => c.NameAr).IsRequired().HasMaxLength(100);
        builder.Property(c => c.NameEn).IsRequired().HasMaxLength(100);

        
        builder.HasIndex(c => new { c.GovernorateId, c.NameAr }).IsUnique();
        builder.HasIndex(c => new { c.GovernorateId, c.NameEn }).IsUnique();

        builder.HasOne(c => c.Governorate)
            .WithMany(g => g.Cities)
            .HasForeignKey(c => c.GovernorateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}