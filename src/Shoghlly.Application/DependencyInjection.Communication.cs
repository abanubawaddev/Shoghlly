using Microsoft.Extensions.DependencyInjection;
using Shoghlly.Application.Services;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.Application;

public static partial class DependencyInjection
{
    static partial void AddCommunication(IServiceCollection services)
    {
        services.AddScoped<IJobRequestService, JobRequestService>();
        services.AddScoped<IOfferService, OfferService>();
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<ISearchService, SearchService>();
    }
}