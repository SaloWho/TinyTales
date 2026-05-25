using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Modules.Learning.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Learning.Features.GetNextExercise;

internal sealed class GetNextExerciseHandler : IRequestHandler<GetNextExerciseQuery, MathExerciseResponse>
{
    private readonly LearningDbContext _dbContext;

    public GetNextExerciseHandler(LearningDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MathExerciseResponse> Handle(GetNextExerciseQuery request, CancellationToken cancellationToken)
    {
        var activity = await _dbContext.LearningActivities
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Slug == request.ActivitySlug && item.IsPublished, cancellationToken);

        if (activity is null)
        {
            throw new NotFoundException($"Published learning activity '{request.ActivitySlug}' was not found.");
        }

        var exerciseCount = await _dbContext.MathExercises
            .Where(exercise => exercise.ActivityId == activity.Id)
            .CountAsync(cancellationToken);

        if (exerciseCount == 0)
        {
            throw new NotFoundException($"No exercises are available for activity '{request.ActivitySlug}'.");
        }

        var skip = Random.Shared.Next(0, exerciseCount);
        var exercise = await _dbContext.MathExercises
            .AsNoTracking()
            .Where(item => item.ActivityId == activity.Id)
            .OrderBy(item => item.Id)
            .Skip(skip)
            .FirstAsync(cancellationToken);

        return MathExerciseResponse.FromExercise(exercise);
    }
}
