using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TinyTales.Modules.Stories.Features.BrowsePublishedStories;
using TinyTales.Modules.Stories.Features.CreateStory;
using TinyTales.Modules.Stories.Features.GetStoryBySlug;
using TinyTales.Modules.Stories.Features.PublishStory;
using TinyTales.Modules.Stories.Features.UnpublishStory;
using TinyTales.Modules.Stories.Features.UpdateStory;

namespace TinyTales.Modules.Stories.Endpoints;

internal static class StoriesEndpoints
{
    public static IEndpointRouteBuilder MapStoriesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var publicGroup = endpoints.MapGroup("/api/stories").WithTags("Stories");

        publicGroup.MapGet("/health", () => Results.Ok(new { module = "Stories", status = "Healthy" }))
            .WithName("StoriesHealth");

        publicGroup.MapGet("/", async (
                ISender sender,
                int page = 1,
                int pageSize = 20,
                string? tag = null,
                string? language = null,
                int? age = null,
                CancellationToken cancellationToken = default) =>
            {
                var result = await sender.Send(
                    new BrowsePublishedStoriesQuery(page, pageSize, tag, language, age),
                    cancellationToken);

                return Results.Ok(result);
            })
            .WithName("BrowsePublishedStories");

        publicGroup.MapGet("/{slug}", async (
                string slug,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetStoryBySlugQuery(slug), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("GetPublishedStoryBySlug");

        var adminGroup = endpoints.MapGroup("/api/admin/stories").WithTags("Stories Admin");

        adminGroup.MapPost("/", async (
                UpsertStoryRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    new CreateStoryCommand(
                        request.Title,
                        request.Slug,
                        request.Description,
                        request.Content,
                        request.CoverImageUrl,
                        request.AgeFrom,
                        request.AgeTo,
                        request.ReadingLevel,
                        request.Language,
                        request.Illustrations ?? [],
                        request.Tags ?? []),
                    cancellationToken);

                return Results.Created($"/api/stories/{result.Slug}", result);
            })
            .WithName("CreateStory");

        adminGroup.MapPut("/{id:guid}", async (
                Guid id,
                UpsertStoryRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    new UpdateStoryCommand(
                        id,
                        request.Title,
                        request.Slug,
                        request.Description,
                        request.Content,
                        request.CoverImageUrl,
                        request.AgeFrom,
                        request.AgeTo,
                        request.ReadingLevel,
                        request.Language,
                        request.Illustrations ?? [],
                        request.Tags ?? []),
                    cancellationToken);

                return Results.Ok(result);
            })
            .WithName("UpdateStory");

        adminGroup.MapPost("/{id:guid}/publish", async (
                Guid id,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new PublishStoryCommand(id), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("PublishStory");

        adminGroup.MapPost("/{id:guid}/unpublish", async (
                Guid id,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new UnpublishStoryCommand(id), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("UnpublishStory");

        return endpoints;
    }
}
