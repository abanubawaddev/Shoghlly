using Scalar.AspNetCore;
using Shoghlly.API.Extensions;
using Shoghlly.API.Middlewares;
using Shoghlly.Application;
using Shoghlly.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// AddOpenApi() is already called inside AddApiServices.
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApiServices(builder.Configuration)
    .AddJwtAuthentication(builder.Configuration)
    .AddCommunicationApi();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors(Shoghlly.API.Extensions.ServiceCollectionExtensions.CorsPolicyName);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapCommunication();

app.Run();