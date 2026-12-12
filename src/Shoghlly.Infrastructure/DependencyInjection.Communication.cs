using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shoghlly.Application.Interfaces;
using Shoghlly.Infrastructure.Repositories;

namespace Shoghlly.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddCommunication(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IJobRequestRepository, JobRequestRepository>();
        services.AddScoped<IOfferRepository, OfferRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<ISearchRepository, SearchRepository>();
        services.AddScoped<IMarketplaceDirectory, MarketplaceDirectory>();
    }
}