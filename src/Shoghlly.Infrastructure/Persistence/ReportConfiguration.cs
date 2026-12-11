using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Support;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Bookings;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.Property(r => r.Reason).IsRequired().HasMaxLength(1000);

        // A report targets a listing or a user, never both and never neither.
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Report_OneTarget",
            "([ListingId] IS NOT NULL AND [ReportedUserId] IS NULL) OR ([ListingId] IS NULL AND [ReportedUserId] IS NOT NULL)"));

        builder.HasOne(r => r.Reporter).WithMany().HasForeignKey(r => r.ReporterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Listing).WithMany().HasForeignKey(r => r.ListingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.ReportedUser).WithMany().HasForeignKey(r => r.ReportedUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.HandledBy).WithMany().HasForeignKey(r => r.HandledById).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.Status);
    }
}
