using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Bookings;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Enums;

namespace Shoghlly.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BookingsController(IBookingService bookings) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingDto dto, CancellationToken ct)
    {
        var booking = await bookings.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => Ok(await bookings.GetByIdAsync(id, ct));

    [HttpGet]
    public async Task<IActionResult> GetMine(
        [FromQuery] bool asProvider = false,
        [FromQuery] BookingStatus? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await bookings.GetMyBookingsAsync(asProvider, status, page, pageSize, ct));

    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id, CancellationToken ct)
        => Ok(await bookings.StartAsync(id, ct));

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, CancellationToken ct)
        => Ok(await bookings.MarkCompletedAsync(id, ct));

    [HttpPost("{id:int}/confirm")]
    public async Task<IActionResult> Confirm(int id, CancellationToken ct)
        => Ok(await bookings.ConfirmAsync(id, ct));

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancelBookingDto dto, CancellationToken ct)
        => Ok(await bookings.CancelAsync(id, dto, ct));
}
