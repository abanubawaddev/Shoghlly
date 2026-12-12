using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Accounts;

public class ProviderAreaConfiguration : IEntityTypeConfiguration<ProviderArea>
{
    public void Configure(EntityTypeBuilder<ProviderArea> builder)
    {
        builder.HasKey(a => new { a.ProviderId, a.CityId });

        builder.HasOne(a => a.Provider)
            .WithMany(p => p.Areas)
            .HasForeignKey(a => a.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.City)
            .WithMany()
            .HasForeignKey(a => a.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}