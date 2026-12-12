using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shoghlly.Domain.Entities.Chat;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Infrastructure.Persistence.Configurations.Communication;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> b)
    {
        b.ToTable("Message");
        b.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Body).HasMaxLength(2000);
        b.Property(x => x.MediaUrl).HasMaxLength(500);

        b.HasOne(x => x.Offer).WithMany().HasForeignKey(x => x.OfferId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.SenderId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.ConversationId, x.CreatedAt });
    }
}

