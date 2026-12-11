using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Notifications;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Bookings;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.Property(n => n.Type).IsRequired().HasMaxLength(100);
        builder.Property(n => n.TitleAr).IsRequired().HasMaxLength(200);
        builder.Property(n => n.TitleEn).IsRequired().HasMaxLength(200);
        builder.Property(n => n.BodyAr).IsRequired().HasMaxLength(1000);
        builder.Property(n => n.BodyEn).IsRequired().HasMaxLength(1000);
        builder.Property(n => n.TargetUrl).HasMaxLength(500);

        builder.HasOne(n => n.User).WithMany().HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(n => new { n.UserId, n.ReadAt });
    }
}
