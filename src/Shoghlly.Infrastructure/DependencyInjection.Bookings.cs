using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shoghlly.Application.Interfaces;
using Shoghlly.Infrastructure.Repositories;

namespace Shoghlly.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddBookings(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
    }
}
