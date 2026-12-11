using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Reviews;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController(IReviewService reviews) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateReviewDto dto, CancellationToken ct)
    {
        var review = await reviews.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetForBooking), new { bookingId = review.BookingId }, review);
    }

    [HttpGet("provider/{providerId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetForProvider(
        int providerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await reviews.GetForProviderAsync(providerId, page, pageSize, ct));

    [HttpGet("booking/{bookingId:int}")]
    [Authorize]
    public async Task<IActionResult> GetForBooking(int bookingId, CancellationToken ct)
        => Ok(await reviews.GetForBookingAsync(bookingId, ct));
}
