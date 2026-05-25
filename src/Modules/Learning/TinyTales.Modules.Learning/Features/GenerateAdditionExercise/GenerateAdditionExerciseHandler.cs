using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Learning.Domain;
using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Modules.Learning.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Learning.Features.GenerateAdditionExercise;

internal sealed class GenerateAdditionExerciseHandler : IRequestHandler<GenerateAdditionExerciseCommand, MathExerciseResponse>
{
    private readonly LearningDbContext _dbContext;

    public GenerateAdditionExerciseHandler(LearningDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MathExerciseResponse> Handle(GenerateAdditionExerciseCommand request, CancellationToken cancellationToken)
    {
        var activity = await _dbContext.LearningActivities.FirstOrDefaultAsync(item => item.Id == request.ActivityId, cancellationToken);
        if (activity is null)
        {
            throw new NotFoundException($"Learning activity '{request.ActivityId}' was not found.");
        }

        if (activity.ActivityType != ActivityType.Addition)
        {
            throw new ConflictException("Addition exercises can only be generated for Addition activities.");
        }

        var left = Random.Shared.Next(1, 11);
        var right = Random.Shared.Next(1, 11);
        var correctAnswer = left + right;
        var exercise = MathExercise.Create(
            activity.Id,
            $"What is {left} + {right}?",
            left,
            right,
            ExerciseOperator.Addition,
            correctAnswer,
            ExerciseOptionGenerator.CreateOptionsJson(correctAnswer, 1, 20),
            request.IllustrationUrl);

        _dbContext.MathExercises.Add(exercise);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MathExerciseResponse.FromExercise(exercise);
    }
}
