using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NotificationsController(INotificationInboxService inbox) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMine(
        [FromQuery] bool unreadOnly = false, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await inbox.GetMineAsync(unreadOnly, page, pageSize, ct));

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount(CancellationToken ct)
        => Ok(new { count = await inbox.GetUnreadCountAsync(ct) });

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken ct)
    {
        await inbox.MarkAsReadAsync(id, ct);
        return NoContent();
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
        => Ok(new { marked = await inbox.MarkAllAsReadAsync(ct) });
}
