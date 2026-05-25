using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Learning.Domain;
using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Modules.Learning.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Learning.Features.GenerateSubtractionExercise;

internal sealed class GenerateSubtractionExerciseHandler : IRequestHandler<GenerateSubtractionExerciseCommand, MathExerciseResponse>
{
    private readonly LearningDbContext _dbContext;

    public GenerateSubtractionExerciseHandler(LearningDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MathExerciseResponse> Handle(GenerateSubtractionExerciseCommand request, CancellationToken cancellationToken)
    {
        var activity = await _dbContext.LearningActivities.FirstOrDefaultAsync(item => item.Id == request.ActivityId, cancellationToken);
        if (activity is null)
        {
            throw new NotFoundException($"Learning activity '{request.ActivityId}' was not found.");
        }

        if (activity.ActivityType != ActivityType.Subtraction)
        {
            throw new ConflictException("Subtraction exercises can only be generated for Subtraction activities.");
        }

        var left = Random.Shared.Next(1, 11);
        var right = Random.Shared.Next(1, left + 1);
        var correctAnswer = left - right;
        var exercise = MathExercise.Create(
            activity.Id,
            $"What is {left} - {right}?",
            left,
            right,
            ExerciseOperator.Subtraction,
            correctAnswer,
            ExerciseOptionGenerator.CreateOptionsJson(correctAnswer, 0, 10),
            request.IllustrationUrl);

        _dbContext.MathExercises.Add(exercise);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MathExerciseResponse.FromExercise(exercise);
    }
}
