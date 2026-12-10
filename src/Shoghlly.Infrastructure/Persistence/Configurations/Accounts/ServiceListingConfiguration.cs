using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class ServiceListingConfiguration : IEntityTypeConfiguration<ServiceListing>
{
    public void Configure(EntityTypeBuilder<ServiceListing> builder)
    {
        builder.Property(l => l.Title).IsRequired().HasMaxLength(150);
        builder.Property(l => l.Description).IsRequired().HasMaxLength(4000);
        builder.Property(l => l.Price).HasPrecision(18, 2);

        builder.Property(l => l.PricingType).HasConversion<string>().HasMaxLength(20);
        builder.Property(l => l.Unit).HasConversion<string>().HasMaxLength(20);
        builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);

       
        builder.HasIndex(l => new { l.Status, l.CategoryId });

        builder.HasOne(l => l.Provider)
            .WithMany(p => p.Listings)
            .HasForeignKey(l => l.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.Category)
            .WithMany(c => c.Listings)
            .HasForeignKey(l => l.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}