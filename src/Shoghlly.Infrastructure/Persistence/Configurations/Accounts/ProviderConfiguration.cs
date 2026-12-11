using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class ProviderConfiguration : IEntityTypeConfiguration<Provider>
{
    public void Configure(EntityTypeBuilder<Provider> builder)
    {
        builder.Property(p => p.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.DisplayName).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Bio).HasMaxLength(2000);
        builder.Property(p => p.CommercialRegNo).HasMaxLength(50);
        builder.Property(p => p.Address).HasMaxLength(300);
        builder.Property(p => p.LogoUrl).HasMaxLength(500);
        builder.Property(p => p.AverageRating).HasPrecision(3, 2);

        
        builder.HasIndex(p => new { p.OwnerUserId, p.Type }).IsUnique();

        builder.HasOne(p => p.Owner)
            .WithMany(u => u.Providers)
            .HasForeignKey(p => p.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.City)
            .WithMany()
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}