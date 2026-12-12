using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Chat;

public class Conversation : BaseEntity
{
    public int CustomerId { get; set; }
    public int ProviderId { get; set; }
    public int? ListingId { get; set; }
    public int? JobRequestId { get; set; }
    public List<Message> Messages { get; set; } = [];
}
