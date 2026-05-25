using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Modules.Learning.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Learning.Features.SubmitAnswer;

internal sealed class SubmitAnswerHandler : IRequestHandler<SubmitAnswerCommand, SubmitAnswerResponse>
{
    private readonly LearningDbContext _dbContext;

    public SubmitAnswerHandler(LearningDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SubmitAnswerResponse> Handle(SubmitAnswerCommand request, CancellationToken cancellationToken)
    {
        var exercise = await _dbContext.MathExercises
            .AsNoTracking()
            .Include(item => item.Activity)
            .FirstOrDefaultAsync(item => item.Id == request.ExerciseId && item.Activity.IsPublished, cancellationToken);

        if (exercise is null)
        {
            throw new NotFoundException($"Exercise '{request.ExerciseId}' was not found.");
        }

        var isCorrect = request.Answer == exercise.CorrectAnswer;
        var points = isCorrect ? 10 : 0;
        var stars = isCorrect ? 3 : 1;
        var feedback = isCorrect
            ? "Great job! You found the right answer."
            : $"Good try! The answer is {exercise.CorrectAnswer}. Let's try another one.";

        return new SubmitAnswerResponse(
            exercise.Id,
            isCorrect,
            exercise.CorrectAnswer,
            feedback,
            points,
            stars);
    }
}
