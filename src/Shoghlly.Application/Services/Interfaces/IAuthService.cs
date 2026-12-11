using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Auth;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.Application.Services.Interfaces;

public interface IAuthService
{
    
    Task<Result<AuthResponseDto>> GoogleLoginAsync(GoogleLoginDto dto, CancellationToken ct = default);

    Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default);
}