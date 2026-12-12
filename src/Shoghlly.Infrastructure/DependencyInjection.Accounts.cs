using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shoghlly.Infrastructure.Identity;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Infrastructure.Persistence.Seed;
using Shoghlly.Infrastructure.Repositories;
using Shoghlly.Application.Interfaces;
using Shoghlly.Infrastructure.Identity;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Infrastructure.Persistence.Seed;
using Shoghlly.Infrastructure.Repositories;

namespace Shoghlly.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddAccounts(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<GoogleAuthOptions>(configuration.GetSection(GoogleAuthOptions.SectionName));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProviderRepository, ProviderRepository>();
        services.AddScoped<IListingRepository, ListingRepository>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IGoogleAuthService, GoogleAuthService>();


        services.AddScoped<ISeeder, RoleSeed>();
        services.AddScoped<ISeeder, LocationSeed>();
        services.AddScoped<ISeeder, CategorySeed>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
    }
}