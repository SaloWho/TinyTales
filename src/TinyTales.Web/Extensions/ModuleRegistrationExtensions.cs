using TinyTales.Modules.Games;
using TinyTales.Modules.Identity;
using TinyTales.Modules.Learning;
using TinyTales.Modules.Stories;
using TinyTales.Modules.UserProgress;

namespace TinyTales.Web.Extensions;

public static class ModuleRegistrationExtensions
{
    public static IServiceCollection AddTinyTalesModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddStoriesModule(configuration);
        services.AddGamesModule(configuration);
        services.AddLearningModule(configuration);
        services.AddUserProgressModule(configuration);
        services.AddIdentityModule(configuration);

        return services;
    }

    public static IEndpointRouteBuilder MapTinyTalesModules(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStoriesModule();
        endpoints.MapGamesModule();
        endpoints.MapLearningModule();
        endpoints.MapUserProgressModule();
        endpoints.MapIdentityModule();

        return endpoints;
    }
}
