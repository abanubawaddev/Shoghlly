using Microsoft.VisualBasic;
using Shoghlly.Domain.Common;
using Shoghlly.Domain.Enums;
 using Shoghlly.Domain.Entities.Chat;
namespace Shoghlly.Domain.Entities.Requests;

public class Offer : BaseEntity
{
    public int ProviderId { get; set; }
    public int? JobRequestId { get; set; }
    public JobRequest? JobRequest { get; set; }
    public int? ConversationId { get; set; }
    public Conversation? Conversation { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public int? DurationDays { get; set; }
    public DateTime? ProposedDate { get; set; }
    public OfferStatus Status { get; set; } = OfferStatus.Pending;
    public byte[] RowVersion { get; set; } = [];
}