using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Communication;

public class JobRequestGovernorateConfiguration : IEntityTypeConfiguration<JobRequestGovernorate>
{
    public void Configure(EntityTypeBuilder<JobRequestGovernorate> b)
    {
        b.ToTable("JobRequestGovernorate");
        b.HasKey(x => new { x.JobRequestId, x.GovernorateId });
        b.HasOne<Governorate>().WithMany().HasForeignKey(x => x.GovernorateId).OnDelete(DeleteBehavior.Restrict);
    }
}
