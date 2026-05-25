using Serilog;
using MediatR;
using TinyTales.Shared.Behaviors;
using TinyTales.Web.Extensions;
using TinyTales.Web.Infrastructure.Exceptions;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    {
        loggerConfiguration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console();
    });

    builder.Services.AddOpenApi();
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddHealthChecks();
    builder.Services.AddTinyTalesModules(builder.Configuration);
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

    var app = builder.Build();

    app.UseExceptionHandler();
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.MapGet("/", () => Results.Redirect("/api/health"))
        .ExcludeFromDescription();

    app.MapGet("/api/health", () => Results.Ok(new
        {
            application = "TinyTales",
            status = "Healthy"
        }))
        .WithName("GetApiHealth")
        .WithTags("Health");

    app.MapHealthChecks("/health");
    app.MapTinyTalesModules();

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "TinyTales failed to start.");
}
finally
{
    await Log.CloseAndFlushAsync();
}
