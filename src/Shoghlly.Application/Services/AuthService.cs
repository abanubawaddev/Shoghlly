using AutoMapper;
using Microsoft.AspNetCore.Identity;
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
    IPasswordHasher passwordHasher,
    IUserRepository users,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IMapper mapper) : IAuthService
{
    private const string GoogleProvider = "Google";

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        // Never attach a password to an existing account (e.g. a Google account) just because the email matches.
        if (await users.GetByEmailAsync(email, ct) is not null)
            return Result.Failure<AuthResponseDto>("This email is already registered.");

        var customerRole = await users.GetRoleByNameAsync(RoleNames.Customer, ct)
                           ?? throw new DomainException("The Customer role does not exist. Check the role seed.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            Phone = dto.Phone?.Trim(),
            PasswordHash = passwordHasher.Hash(dto.Password)
        };
        user.UserRoles.Add(new UserRole { RoleId = customerRole.Id });

        await users.AddAsync(user, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success(await BuildResponseAsync(user.Id, ct));
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await users.GetByEmailAsync(email, ct);

        // Same message for "no such user", "no password set" and "wrong password".
        if (user?.PasswordHash is null || !passwordHasher.Verify(dto.Password, user.PasswordHash))
            return Result.Failure<AuthResponseDto>("Invalid email or password.");

        if (!user.IsActive)
            throw new ForbiddenException("This account has been deactivated.");

        return Result.Success(await BuildResponseAsync(user.Id, ct));
    }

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

        return Result.Success(await BuildResponseAsync(user.Id, ct));
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();

        var user = await users.GetWithRolesAsync(userId, ct)
                   ?? throw new NotFoundException(nameof(User), userId);

        return mapper.Map<UserDto>(user);
    }

    private async Task<AuthResponseDto> BuildResponseAsync(int userId, CancellationToken ct)
    {
        var saved = await users.GetWithRolesAsync(userId, ct)
                    ?? throw new NotFoundException(nameof(User), userId);

        var roles = saved.UserRoles.Select(ur => ur.Role.Name).ToList();
        var (token, expiresAt) = jwtService.CreateToken(saved, roles);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = mapper.Map<UserDto>(saved)
        };
    }
}