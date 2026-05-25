using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TinyTales.Modules.Games.Features.CreateGame;
using TinyTales.Modules.Games.Features.GetGameBySlug;
using TinyTales.Modules.Games.Features.GetGamesByType;
using TinyTales.Modules.Games.Features.GetPublishedGames;
using TinyTales.Modules.Games.Features.PublishGame;
using TinyTales.Modules.Games.Features.UnpublishGame;
using TinyTales.Modules.Games.Features.UpdateGame;

namespace TinyTales.Modules.Games.Endpoints;

internal static class GamesEndpoints
{
    public static IEndpointRouteBuilder MapGamesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var publicGroup = endpoints.MapGroup("/api/games").WithTags("Games");

        publicGroup.MapGet("/health", () => Results.Ok(new { module = "Games", status = "Healthy" }))
            .WithName("GamesHealth");

        publicGroup.MapGet("/", async (
                ISender sender,
                int page = 1,
                int pageSize = 20,
                string? difficultyLevel = null,
                int? age = null,
                CancellationToken cancellationToken = default) =>
            {
                var result = await sender.Send(
                    new GetPublishedGamesQuery(page, pageSize, difficultyLevel, age),
                    cancellationToken);

                return Results.Ok(result);
            })
            .WithName("GetPublishedGames");

        publicGroup.MapGet("/types/{gameType}", async (
                string gameType,
                ISender sender,
                int page = 1,
                int pageSize = 20,
                int? age = null,
                CancellationToken cancellationToken = default) =>
            {
                var result = await sender.Send(
                    new GetGamesByTypeQuery(gameType, page, pageSize, age),
                    cancellationToken);

                return Results.Ok(result);
            })
            .WithName("GetGamesByType");

        publicGroup.MapGet("/{slug}", async (
                string slug,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetGameBySlugQuery(slug), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("GetGameBySlug");

        var adminGroup = endpoints.MapGroup("/api/admin/games").WithTags("Games Admin");

        adminGroup.MapPost("/", async (
                UpsertGameRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    new CreateGameCommand(
                        request.Title,
                        request.Slug,
                        request.Description,
                        request.GameType,
                        request.DifficultyLevel,
                        request.AgeFrom,
                        request.AgeTo,
                        request.ThumbnailUrl,
                        request.Instructions),
                    cancellationToken);

                return Results.Created($"/api/games/{result.Slug}", result);
            })
            .WithName("CreateGame");

        adminGroup.MapPut("/{id:guid}", async (
                Guid id,
                UpsertGameRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    new UpdateGameCommand(
                        id,
                        request.Title,
                        request.Slug,
                        request.Description,
                        request.GameType,
                        request.DifficultyLevel,
                        request.AgeFrom,
                        request.AgeTo,
                        request.ThumbnailUrl,
                        request.Instructions),
                    cancellationToken);

                return Results.Ok(result);
            })
            .WithName("UpdateGame");

        adminGroup.MapPost("/{id:guid}/publish", async (
                Guid id,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new PublishGameCommand(id), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("PublishGame");

        adminGroup.MapPost("/{id:guid}/unpublish", async (
                Guid id,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new UnpublishGameCommand(id), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("UnpublishGame");

        return endpoints;
    }
}
