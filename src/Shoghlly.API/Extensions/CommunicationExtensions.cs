using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Shoghlly.API.Hubs;
using Shoghlly.API.Services;
using Shoghlly.Application.Interfaces;

namespace Shoghlly.API.Extensions;

public static class CommunicationExtensions
{
    public static IServiceCollection AddCommunicationApi(this IServiceCollection services)
    {
        services.AddSignalR()
            .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.AddScoped<IChatNotifier, SignalRChatNotifier>();

       
        services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var token = context.Request.Query["access_token"];
                    if (!string.IsNullOrEmpty(token) && context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        context.Token = token;
                    return Task.CompletedTask;
                }
            });
        return services;
    }

    public static WebApplication MapCommunication(this WebApplication app)
    {
        app.MapHub<ChatHub>("/hubs/chat");
        return app;
    }
}