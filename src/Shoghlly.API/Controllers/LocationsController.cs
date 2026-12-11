using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Locations;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Application.DTOs.Locations;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.API.Controllers;

[ApiController]
[Route("api/locations")]
public class LocationsController(ILocationService locationService) : ControllerBase
{
    [HttpGet("governorates")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<GovernorateDto>>> GetGovernorates(CancellationToken ct)
        => Ok(await locationService.GetGovernoratesAsync(activeOnly: true, ct));

    [HttpGet("governorates/all")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<IReadOnlyList<GovernorateDto>>> GetAllGovernorates(CancellationToken ct)
        => Ok(await locationService.GetGovernoratesAsync(activeOnly: false, ct));

    [HttpGet("governorates/{governorateId:int}/cities")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CityDto>>> GetCities(int governorateId, CancellationToken ct)
        => Ok(await locationService.GetCitiesAsync(governorateId, ct));

    [HttpPost("governorates")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<GovernorateDto>> CreateGovernorate(SaveGovernorateDto dto, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await locationService.CreateGovernorateAsync(dto, ct));

    [HttpPut("governorates/{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<GovernorateDto>> UpdateGovernorate(int id, SaveGovernorateDto dto, CancellationToken ct)
        => Ok(await locationService.UpdateGovernorateAsync(id, dto, ct));

    [HttpPost("cities")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<CityDto>> CreateCity(SaveCityDto dto, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await locationService.CreateCityAsync(dto, ct));

    [HttpPut("cities/{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<CityDto>> UpdateCity(int id, SaveCityDto dto, CancellationToken ct)
        => Ok(await locationService.UpdateCityAsync(id, dto, ct));
}