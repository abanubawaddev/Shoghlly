using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Categories;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Application.DTOs.Categories;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetTree(CancellationToken ct)
        => Ok(await categoryService.GetTreeAsync(activeOnly: true, ct));

    [HttpGet("all")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetFullTree(CancellationToken ct)
        => Ok(await categoryService.GetTreeAsync(activeOnly: false, ct));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
        => Ok(await categoryService.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<CategoryDto>> Create(SaveCategoryDto dto, CancellationToken ct)
    {
        var category = await categoryService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<CategoryDto>> Update(int id, SaveCategoryDto dto, CancellationToken ct)
        => Ok(await categoryService.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await categoryService.DeleteAsync(id, ct);
        return NoContent();
    }
}