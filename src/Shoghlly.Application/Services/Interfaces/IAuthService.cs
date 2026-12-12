using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Auth;

namespace Shoghlly.Application.Services.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> GoogleLoginAsync(GoogleLoginDto dto, CancellationToken ct = default);

    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken ct = default);

    Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken ct = default);

    Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default);
}