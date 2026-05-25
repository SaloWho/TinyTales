using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TinyTales.Modules.Stories.Endpoints;
using TinyTales.Modules.Stories.Persistence;

namespace TinyTales.Modules.Stories;

public static class StoriesModule
{
    public const string Name = "Stories";

    public static IServiceCollection AddStoriesModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is required for the Stories module.");

        services.AddDbContext<StoriesDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__ef_migrations_history", StoriesSchema.Name));
        });

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(StoriesModule).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(StoriesModule).Assembly, includeInternalTypes: true);

        return services;
    }

    public static IEndpointRouteBuilder MapStoriesModule(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapStoriesEndpoints();
    }
}
