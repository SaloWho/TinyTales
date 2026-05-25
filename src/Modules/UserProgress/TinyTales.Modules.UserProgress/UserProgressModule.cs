using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TinyTales.Modules.UserProgress;

public static class UserProgressModule
{
    public const string Name = "UserProgress";

    public static IServiceCollection AddUserProgressModule(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapUserProgressModule(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/user-progress").WithTags(Name);

        group.MapGet("/health", () => Results.Ok(new { module = Name, status = "Healthy" }))
            .WithName("UserProgressHealth");

        return endpoints;
    }
}
