using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class PortfolioItemConfiguration : IEntityTypeConfiguration<PortfolioItem>
{
    public void Configure(EntityTypeBuilder<PortfolioItem> builder)
    {
        builder.Property(i => i.Title).IsRequired().HasMaxLength(150);
        builder.Property(i => i.Description).HasMaxLength(2000);

        builder.HasOne(i => i.Provider)
            .WithMany(p => p.PortfolioItems)
            .HasForeignKey(i => i.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}