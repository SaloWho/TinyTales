using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TinyTales.Modules.Games.Endpoints;
using TinyTales.Modules.Games.Persistence;

namespace TinyTales.Modules.Games;

public static class GamesModule
{
    public const string Name = "Games";

    public static IServiceCollection AddGamesModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is required for the Games module.");

        services.AddDbContext<GamesDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__ef_migrations_history", GamesSchema.Name));
        });

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(GamesModule).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(GamesModule).Assembly, includeInternalTypes: true);

        return services;
    }

    public static IEndpointRouteBuilder MapGamesModule(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapGamesEndpoints();
    }
}
