using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Shoghlly.Application;

public static partial class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddAutoMapper(cfg => { }, assembly);
        services.AddValidatorsFromAssembly(assembly);

        AddAccounts(services);
        AddCommunication(services);
        AddBookings(services);

        return services;
    }

    static partial void AddAccounts(IServiceCollection services);
    static partial void AddCommunication(IServiceCollection services);
    static partial void AddBookings(IServiceCollection services);
}