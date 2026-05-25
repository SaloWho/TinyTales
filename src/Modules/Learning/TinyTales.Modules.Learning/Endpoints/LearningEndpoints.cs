using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TinyTales.Modules.Learning.Features.CreateActivity;
using TinyTales.Modules.Learning.Features.GenerateAdditionExercise;
using TinyTales.Modules.Learning.Features.GenerateSubtractionExercise;
using TinyTales.Modules.Learning.Features.GetActivityBySlug;
using TinyTales.Modules.Learning.Features.GetNextExercise;
using TinyTales.Modules.Learning.Features.SubmitAnswer;

namespace TinyTales.Modules.Learning.Endpoints;

internal static class LearningEndpoints
{
    public static IEndpointRouteBuilder MapLearningEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var publicGroup = endpoints.MapGroup("/api/learning").WithTags("Learning");

        publicGroup.MapGet("/health", () => Results.Ok(new { module = "Learning", status = "Healthy" }))
            .WithName("LearningHealth");

        publicGroup.MapGet("/activities/{slug}", async (
                string slug,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetActivityBySlugQuery(slug), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("GetLearningActivityBySlug");

        publicGroup.MapGet("/activities/{slug}/next-exercise", async (
                string slug,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetNextExerciseQuery(slug), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("GetNextLearningExercise");

        publicGroup.MapPost("/exercises/{id:guid}/submit-answer", async (
                Guid id,
                SubmitAnswerRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new SubmitAnswerCommand(id, request.Answer), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("SubmitLearningAnswer");

        var adminGroup = endpoints.MapGroup("/api/admin/learning").WithTags("Learning Admin");

        adminGroup.MapPost("/activities", async (
                CreateActivityRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    new CreateActivityCommand(
                        request.Title,
                        request.Slug,
                        request.ActivityType,
                        request.DifficultyLevel,
                        request.AgeFrom,
                        request.AgeTo,
                        request.IsPublished),
                    cancellationToken);

                return Results.Created($"/api/learning/activities/{result.Slug}", result);
            })
            .WithName("CreateLearningActivity");

        adminGroup.MapPost("/activities/{id:guid}/exercises/addition", async (
                Guid id,
                GenerateExerciseRequest? request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    new GenerateAdditionExerciseCommand(id, request?.IllustrationUrl),
                    cancellationToken);

                return Results.Created($"/api/learning/exercises/{result.Id}", result);
            })
            .WithName("GenerateAdditionExercise");

        adminGroup.MapPost("/activities/{id:guid}/exercises/subtraction", async (
                Guid id,
                GenerateExerciseRequest? request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    new GenerateSubtractionExerciseCommand(id, request?.IllustrationUrl),
                    cancellationToken);

                return Results.Created($"/api/learning/exercises/{result.Id}", result);
            })
            .WithName("GenerateSubtractionExercise");

        return endpoints;
    }
}
