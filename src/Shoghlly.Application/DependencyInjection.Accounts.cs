using Microsoft.Extensions.DependencyInjection;
using Shoghlly.Application.Services;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.Application;

public static partial class DependencyInjection
{
    static partial void AddAccounts(IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProviderService, ProviderService>();
        services.AddScoped<IListingService,  ListingService>();
    }
}