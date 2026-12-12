using Shoghlly.Domain.Common;

namespace Shoghlly.Domain.Entities.Requests;

public class JobRequestImage : BaseEntity
{
    public int JobRequestId { get; set; }
    public string ImageUrl { get; set; } = "";
}