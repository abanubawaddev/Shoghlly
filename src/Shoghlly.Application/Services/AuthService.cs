using AutoMapper;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Auth;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Exceptions;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Auth;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class AuthService(
    IGoogleAuthService googleAuth,
    IJwtService jwtService,
    IUserRepository users,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IMapper mapper) : IAuthService
{
    private const string GoogleProvider = "Google";

    public async Task<Result<AuthResponseDto>> GoogleLoginAsync(GoogleLoginDto dto, CancellationToken ct = default)
    {
        var validation = await googleAuth.ValidateIdTokenAsync(dto.IdToken, ct);
        if (validation.IsFailure)
            return Result.Failure<AuthResponseDto>(validation.Error ?? "Invalid Google token.");

        var google = validation.Value!;
        var email = google.Email.Trim().ToLowerInvariant();

        // The same Google account first, then an existing account with the same email (e.g. the seeded admin)
        var user = await users.GetByExternalLoginAsync(GoogleProvider, google.Subject, ct)
                   ?? await users.GetByEmailAsync(email, ct);

        if (user is null)
        {
            var customerRole = await users.GetRoleByNameAsync(RoleNames.Customer, ct)
                               ?? throw new DomainException("The Customer role does not exist. Check the role seed.");

            user = new User
            {
                FullName = google.FullName,
                Email = email,
                PhotoUrl = google.PictureUrl
            };
            user.UserRoles.Add(new UserRole { RoleId = customerRole.Id });

            await users.AddAsync(user, ct);
        }
        else if (!user.IsActive)
        {
            throw new ForbiddenException("This account has been deactivated.");
        }

        user.PhotoUrl ??= google.PictureUrl;

        if (!user.ExternalLogins.Any(l => l.LoginProvider == GoogleProvider && l.ProviderKey == google.Subject))
        {
            user.ExternalLogins.Add(new ExternalLogin
            {
                LoginProvider = GoogleProvider,
                ProviderKey = google.Subject
            });
        }

        await unitOfWork.SaveChangesAsync(ct);

        
        var saved = await users.GetWithRolesAsync(user.Id, ct)
                    ?? throw new NotFoundException(nameof(User), user.Id);

        var roles = saved.UserRoles.Select(ur => ur.Role.Name).ToList();
        var (token, expiresAt) = jwtService.CreateToken(saved, roles);

        return Result.Success(new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = mapper.Map<UserDto>(saved)
        });
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();

        var user = await users.GetWithRolesAsync(userId, ct)
                   ?? throw new NotFoundException(nameof(User), userId);

        return mapper.Map<UserDto>(user);
    }
}