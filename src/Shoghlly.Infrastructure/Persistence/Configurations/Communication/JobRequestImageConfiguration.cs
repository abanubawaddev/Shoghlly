using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Requests;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Communication;

public class JobRequestImageConfiguration : IEntityTypeConfiguration<JobRequestImage>
{
    public void Configure(EntityTypeBuilder<JobRequestImage> b)
    {
        b.ToTable("JobRequestImage");
        b.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
    }
}