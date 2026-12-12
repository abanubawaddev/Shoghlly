using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Communication;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> b)
    {
        b.ToTable("Offer", t => t.HasCheckConstraint("CK_Offer_OneParent",
            "([JobRequestId] IS NULL AND [ConversationId] IS NOT NULL) OR ([JobRequestId] IS NOT NULL AND [ConversationId] IS NULL)"));

        b.Property(x => x.Price).HasPrecision(12, 2);
        b.Property(x => x.Description).HasMaxLength(1000).IsRequired();
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne(x => x.Conversation).WithMany().HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Provider>().WithMany().HasForeignKey(x => x.ProviderId).OnDelete(DeleteBehavior.Restrict);

       
        b.HasIndex(x => new { x.JobRequestId, x.ProviderId }).IsUnique()
            .HasFilter("[JobRequestId] IS NOT NULL AND [IsDeleted] = 0");
    }
}