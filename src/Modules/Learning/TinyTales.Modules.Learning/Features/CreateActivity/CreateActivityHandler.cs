using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Learning.Domain;
using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Modules.Learning.Infrastructure;
using TinyTales.Modules.Learning.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Learning.Features.CreateActivity;

internal sealed class CreateActivityHandler : IRequestHandler<CreateActivityCommand, LearningActivityResponse>
{
    private readonly LearningDbContext _dbContext;

    public CreateActivityHandler(LearningDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<LearningActivityResponse> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
    {
        var slug = SlugGenerator.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        var slugExists = await _dbContext.LearningActivities.AnyAsync(activity => activity.Slug == slug, cancellationToken);

        if (slugExists)
        {
            throw new ConflictException($"A learning activity with slug '{slug}' already exists.");
        }

        var activity = LearningActivity.Create(
            request.Title,
            slug,
            LearningEnumParser.ParseActivityType(request.ActivityType),
            LearningEnumParser.ParseDifficultyLevel(request.DifficultyLevel),
            request.AgeFrom,
            request.AgeTo,
            request.IsPublished);

        _dbContext.LearningActivities.Add(activity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new LearningActivityResponse(
            activity.Id,
            activity.Title,
            activity.Slug,
            activity.ActivityType.ToString(),
            activity.DifficultyLevel.ToString(),
            activity.AgeFrom,
            activity.AgeTo,
            activity.IsPublished);
    }
}
