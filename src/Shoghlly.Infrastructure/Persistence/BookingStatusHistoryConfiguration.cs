using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Bookings;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Bookings;

public class BookingStatusHistoryConfiguration : IEntityTypeConfiguration<BookingStatusHistory>
{
    public void Configure(EntityTypeBuilder<BookingStatusHistory> builder)
    {
        builder.Property(h => h.Reason).HasMaxLength(500);

        builder.HasOne(h => h.Booking).WithMany(b => b.StatusHistory)
            .HasForeignKey(h => h.BookingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.ChangedBy).WithMany()
            .HasForeignKey(h => h.ChangedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => h.BookingId);
    }
}
