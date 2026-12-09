using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shoghlly.Application.Interfaces;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Infrastructure.Repositories;
using Shoghlly.Application.Interfaces;
using Shoghlly.Infrastructure.ExternalServices;
using Shoghlly.Infrastructure.Repositories;

namespace Shoghlly.Infrastructure;

public static partial class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IFileStorageService, FileStorageService>();

        services.AddHostedService<DatabaseInitializer>();

        AddAccounts(services, configuration);
        AddCommunication(services, configuration);
        AddBookings(services, configuration);

        return services;
    }

    static partial void AddAccounts(IServiceCollection services, IConfiguration configuration);
    static partial void AddCommunication(IServiceCollection services, IConfiguration configuration);
    static partial void AddBookings(IServiceCollection services, IConfiguration configuration);
}