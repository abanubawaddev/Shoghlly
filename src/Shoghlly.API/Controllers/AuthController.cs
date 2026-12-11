using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.DTOs.Auth;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Application.DTOs.Auth;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    
    [HttpPost("google")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> GoogleLogin(GoogleLoginDto dto, CancellationToken ct)
    {
        var result = await authService.GoogleLoginAsync(dto, ct);

        if (result.IsFailure)
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = result.Error
            });

        return Ok(result.Value);
    }

    [Authorize]
    public async Task<ActionResult<UserDto>> GetMe(CancellationToken ct)
        => Ok(await authService.GetCurrentUserAsync(ct));
}