using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Support;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Enums;

namespace Shoghlly.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(IReportService reports) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateReportDto dto, CancellationToken ct)
        => Ok(await reports.CreateAsync(dto, ct));

    [HttpGet]
    [Authorize(Roles = "Admin,Support")]
    public async Task<IActionResult> GetAll(
        [FromQuery] CaseStatus? status = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await reports.GetAllAsync(status, page, pageSize, ct));

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Support")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => Ok(await reports.GetByIdAsync(id, ct));

    [HttpPut("{id:int}/handle")]
    [Authorize(Roles = "Admin,Support")]
    public async Task<IActionResult> Handle(int id, HandleReportDto dto, CancellationToken ct)
        => Ok(await reports.HandleAsync(id, dto, ct));
}
