using Microsoft.Extensions.DependencyInjection;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.Application;

public static partial class DependencyInjection
{
    static partial void AddBookings(IServiceCollection services)
    {
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IBookingCreator, BookingCreator>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ICompareService, CompareService>();

        // One class serves both: sending (used by every module) and the user's inbox.
        services.AddScoped<NotificationService>();
        services.AddScoped<INotificationService>(sp => sp.GetRequiredService<NotificationService>());
        services.AddScoped<INotificationInboxService>(sp => sp.GetRequiredService<NotificationService>());
    }
}