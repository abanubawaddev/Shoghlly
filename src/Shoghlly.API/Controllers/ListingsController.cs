using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Listings;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Listings;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[Route("api/listings")]
public class ListingsController(IListingService listingService) : ControllerBase
{
   
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ListingDto>> GetById(int id, CancellationToken ct)
        => Ok(await listingService.GetByIdAsync(id, ct));

    
    [HttpGet("/api/providers/{providerId:int}/listings")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<ListingDto>>> GetByProvider(
        int providerId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await listingService.GetByProviderAsync(providerId, page, pageSize, ct));

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ListingDto>> Create(CreateListingDto dto, CancellationToken ct)
    {
        var listing = await listingService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = listing.Id }, listing);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ListingDto>> Update(int id, UpdateListingDto dto, CancellationToken ct)
        => Ok(await listingService.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await listingService.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/images")]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ListingDto>> AddImage(int id, [FromForm] IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return Ok(await listingService.AddImageAsync(id, stream, file.FileName, ct));
    }

    [HttpDelete("{id:int}/images/{imageId:int}")]
    [Authorize]
    public async Task<IActionResult> RemoveImage(int id, int imageId, CancellationToken ct)
    {
        await listingService.RemoveImageAsync(id, imageId, ct);
        return NoContent();
    }
}