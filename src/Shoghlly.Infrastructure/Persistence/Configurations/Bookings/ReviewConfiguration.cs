using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Reviews;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Bookings;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.Property(r => r.Comment).HasMaxLength(1000);

        builder.ToTable(t => t.HasCheckConstraint("CK_Review_OverallRating", "[OverallRating] BETWEEN 1 AND 5"));

        builder.HasOne(r => r.Booking).WithMany(b => b.Reviews)
            .HasForeignKey(r => r.BookingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Reviewer).WithMany()
            .HasForeignKey(r => r.ReviewerId).OnDelete(DeleteBehavior.Restrict);

        // One review per side of a booking.
        builder.HasIndex(r => new { r.BookingId, r.Direction }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}
