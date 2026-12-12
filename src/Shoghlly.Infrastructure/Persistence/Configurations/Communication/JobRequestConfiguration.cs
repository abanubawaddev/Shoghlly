using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Communication;

public class JobRequestConfiguration : IEntityTypeConfiguration<JobRequest>
{
    public void Configure(EntityTypeBuilder<JobRequest> b)
    {
        b.ToTable("JobRequest");
        b.Property(x => x.Title).HasMaxLength(150).IsRequired();
        b.Property(x => x.Description).HasMaxLength(2000).IsRequired();
        b.Property(x => x.Budget).HasPrecision(12, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasMany(x => x.Governorates).WithOne().HasForeignKey(x => x.JobRequestId);
        b.HasMany(x => x.Images).WithOne().HasForeignKey(x => x.JobRequestId);
        b.HasMany(x => x.Offers).WithOne(x => x.JobRequest).HasForeignKey(x => x.JobRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<User>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<City>().WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.CustomerId);
        b.HasIndex(x => new { x.Status, x.CategoryId });
    }
}