using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TinyTales.Modules.Learning.Endpoints;
using TinyTales.Modules.Learning.Persistence;

namespace TinyTales.Modules.Learning;

public static class LearningModule
{
    public const string Name = "Learning";

    public static IServiceCollection AddLearningModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is required for the Learning module.");

        services.AddDbContext<LearningDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__ef_migrations_history", LearningSchema.Name));
        });

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(LearningModule).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(LearningModule).Assembly, includeInternalTypes: true);

        return services;
    }

    public static IEndpointRouteBuilder MapLearningModule(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapLearningEndpoints();
    }
}
