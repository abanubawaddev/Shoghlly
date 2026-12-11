using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Providers;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Application.DTOs.Providers;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

public record SetAvailabilityRequest(bool IsAvailableNow);

[ApiController]
[Route("api/providers")]
public class ProvidersController(IProviderService providerService) : ControllerBase
{
    >
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProviderDto>> GetById(int id, CancellationToken ct)
        => Ok(await providerService.GetByIdAsync(id, ct));

    [HttpGet("mine")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<ProviderDto>>> GetMine(CancellationToken ct)
        => Ok(await providerService.GetMineAsync(ct));

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ProviderDto>> Create(CreateProviderDto dto, CancellationToken ct)
    {
        var provider = await providerService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = provider.Id }, provider);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ProviderDto>> Update(int id, UpdateProviderDto dto, CancellationToken ct)
        => Ok(await providerService.UpdateAsync(id, dto, ct));

    [HttpPatch("{id:int}/availability")]
    [Authorize]
    public async Task<ActionResult<ProviderDto>> SetAvailability(int id, SetAvailabilityRequest request, CancellationToken ct)
        => Ok(await providerService.SetAvailabilityAsync(id, request.IsAvailableNow, ct));

    [HttpPut("{id:int}/logo")]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ProviderDto>> SetLogo(int id, [FromForm] IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return Ok(await providerService.SetLogoAsync(id, stream, file.FileName, ct));
    }


    [HttpGet("{id:int}/portfolio")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PortfolioItemDto>>> GetPortfolio(int id, CancellationToken ct)
        => Ok(await providerService.GetPortfolioAsync(id, ct));

    /// <summary>Create a portfolio item. Add its images afterwards with the images endpoint.</summary>
    [HttpPost("{id:int}/portfolio")]
    [Authorize]
    public async Task<ActionResult<PortfolioItemDto>> AddPortfolioItem(int id, CreatePortfolioItemDto dto, CancellationToken ct)
    {
        var item = await providerService.AddPortfolioItemAsync(id, dto, ct);
        return CreatedAtAction(nameof(GetPortfolio), new { id }, item);
    }

    [HttpPost("{id:int}/portfolio/{itemId:int}/images")]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PortfolioItemDto>> AddPortfolioImage(
        int id, int itemId, [FromForm] IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return Ok(await providerService.AddPortfolioImageAsync(id, itemId, stream, file.FileName, ct));
    }

    [HttpDelete("{id:int}/portfolio/{itemId:int}/images/{imageId:int}")]
    [Authorize]
    public async Task<IActionResult> RemovePortfolioImage(int id, int itemId, int imageId, CancellationToken ct)
    {
        await providerService.RemovePortfolioImageAsync(id, itemId, imageId, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}/portfolio/{itemId:int}")]
    [Authorize]
    public async Task<IActionResult> DeletePortfolioItem(int id, int itemId, CancellationToken ct)
    {
        await providerService.DeletePortfolioItemAsync(id, itemId, ct);
        return NoContent();
    }
}