using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class PortfolioImageConfiguration : IEntityTypeConfiguration<PortfolioImage>
{
    public void Configure(EntityTypeBuilder<PortfolioImage> builder)
    {
        builder.Property(i => i.ImageUrl).IsRequired().HasMaxLength(500);

        builder.HasOne(i => i.PortfolioItem)
            .WithMany(p => p.Images)
            .HasForeignKey(i => i.PortfolioItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
