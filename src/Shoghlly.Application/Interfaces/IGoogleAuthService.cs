using Shoghlly.Application.Common;
using Shoghlly.Application.Common;

namespace Shoghlly.Application.Interfaces;

public record GoogleUserInfo(string Subject, string Email, string FullName, string? PictureUrl);

public interface IGoogleAuthService
{
    
    Task<Result<GoogleUserInfo>> ValidateIdTokenAsync(string idToken, CancellationToken ct = default);
}