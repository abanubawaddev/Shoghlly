using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Entities.Chat;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Communication;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> b)
    {
        b.ToTable("Conversation");

        b.HasMany(x => x.Messages).WithOne().HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<JobRequest>().WithMany().HasForeignKey(x => x.JobRequestId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Provider>().WithMany().HasForeignKey(x => x.ProviderId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ServiceListing>().WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CustomerId, x.ProviderId });
    }
}
