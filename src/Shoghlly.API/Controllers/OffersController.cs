using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Offers;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[Authorize]
[Route("api/offers")]
public class OffersController(IOfferService offers) : ControllerBase
{
    [HttpGet("mine")]
    public async Task<IActionResult> Mine(CancellationToken ct) => Ok(await offers.GetMineAsync(ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateOfferDto dto, CancellationToken ct)
        => Ok(await offers.UpdateAsync(id, dto, ct));

    [HttpPost("{id:int}/withdraw")]
    public async Task<IActionResult> Withdraw(int id, CancellationToken ct)
    {
        await offers.WithdrawAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, CancellationToken ct)
    {
        await offers.RejectAsync(id, ct);
        return NoContent();
    }
}