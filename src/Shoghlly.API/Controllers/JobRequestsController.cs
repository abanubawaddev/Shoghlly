using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.JobRequests;
using Shoghlly.Application.DTOs.Offers;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[Authorize]
[Route("api/job-requests")]
public class JobRequestsController(IJobRequestService jobRequests, IOfferService offers) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateJobRequestDto dto, CancellationToken ct)
    {
        var result = await jobRequests.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct) => Ok(await jobRequests.GetAsync(id, ct));

    [HttpGet("mine")]
    public async Task<IActionResult> Mine(int page = 1, int pageSize = 20, CancellationToken ct = default)
        => Ok(await jobRequests.GetMineAsync(page, pageSize, ct));

    [HttpGet("available")]
    public async Task<IActionResult> Available(int? categoryId, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => Ok(await jobRequests.GetAvailableAsync(categoryId, page, pageSize, ct));

    [HttpPost("{id:int}/images")]
    public async Task<IActionResult> AddImages(int id, List<IFormFile> files, CancellationToken ct)
    {
        var uploads = files.Select(f => new FileUpload(f.OpenReadStream(), f.FileName)).ToList();
        try { return Ok(await jobRequests.AddImagesAsync(id, uploads, ct)); }
        finally { foreach (var upload in uploads) await upload.Content.DisposeAsync(); }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        await jobRequests.CancelAsync(id, ct);
        return NoContent();
    }

    [HttpGet("{id:int}/offers")]
    public async Task<IActionResult> Offers(int id, CancellationToken ct) => Ok(await offers.GetForRequestAsync(id, ct));

    [HttpPost("{id:int}/offers")]
    public async Task<IActionResult> AddOffer(int id, CreateOfferDto dto, CancellationToken ct)
        => Ok(await offers.CreateForRequestAsync(id, dto, ct));
}
