using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/[controller]")]
public class CompareController(ICompareService compare) : ControllerBase
{
    // GET api/compare?ids=1&ids=2&ids=3
    [HttpGet]
    public async Task<IActionResult> Compare([FromQuery] int[] ids, CancellationToken ct)
        => Ok(await compare.CompareAsync(ids, ct));
}
