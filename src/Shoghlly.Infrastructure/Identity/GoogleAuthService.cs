using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using Microsoft.SqlServer.Server;
using Shoghlly.Application.Common;
using Shoghlly.Application.Common;
using Shoghlly.Application.Interfaces;

namespace Shoghlly.Infrastructure.Identity;

public class GoogleAuthOptions
{
    public const string SectionName = "Google";

    public List<string> ClientIds { get; set; } = new();
}

public class GoogleAuthService(IOptions<GoogleAuthOptions> options) : IGoogleAuthService
{
    public async Task<Result<GoogleUserInfo>> ValidateIdTokenAsync(string idToken, CancellationToken ct = default)
    {
        var clientIds = options.Value.ClientIds;
        if (clientIds.Count == 0)
            throw new InvalidOperationException("Google:ClientIds is not configured.");

        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings { Audience = clientIds };
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

            if (!payload.EmailVerified || string.IsNullOrWhiteSpace(payload.Email))
                return Result.Failure<GoogleUserInfo>("The Google account email is not verified.");

            var fullName = string.IsNullOrWhiteSpace(payload.Name) ? payload.Email : payload.Name;

            return Result.Success(new GoogleUserInfo(payload.Subject, payload.Email, fullName, payload.Picture));
        }
        catch (InvalidJwtException)
        {
            return Result.Failure<GoogleUserInfo>("Invalid Google token.");
        }
    }
}