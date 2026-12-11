using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Bookings;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Bookings;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.Property(b => b.AgreedPrice).HasPrecision(12, 2);
        builder.Property(b => b.CommissionRate).HasPrecision(5, 2);
        builder.Property(b => b.CommissionAmount).HasPrecision(12, 2);
        builder.Property(b => b.AddressText).IsRequired().HasMaxLength(300);

        // One booking per offer.
        builder.HasOne(b => b.Offer).WithOne().HasForeignKey<Booking>(b => b.OfferId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Customer).WithMany().HasForeignKey(b => b.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Provider).WithMany().HasForeignKey(b => b.ProviderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.City).WithMany().HasForeignKey(b => b.CityId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => b.OfferId).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(b => new { b.CustomerId, b.Status });
        builder.HasIndex(b => new { b.ProviderId, b.Status });
    }
}
