using System.Text.Json;
using TinyTales.Modules.Learning.Domain;

namespace TinyTales.Modules.Learning.Features.Shared;

public sealed record LearningActivityResponse(
    Guid Id,
    string Title,
    string Slug,
    string ActivityType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    bool IsPublished);

public sealed record LearningActivityDetailsResponse(
    Guid Id,
    string Title,
    string Slug,
    string ActivityType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    bool IsPublished,
    int ExerciseCount)
{
    public static LearningActivityDetailsResponse FromActivity(LearningActivity activity)
    {
        return new LearningActivityDetailsResponse(
            activity.Id,
            activity.Title,
            activity.Slug,
            activity.ActivityType.ToString(),
            activity.DifficultyLevel.ToString(),
            activity.AgeFrom,
            activity.AgeTo,
            activity.IsPublished,
            activity.Exercises.Count);
    }
}

public sealed record MathExerciseResponse(
    Guid Id,
    Guid ActivityId,
    string QuestionText,
    int LeftNumber,
    int RightNumber,
    string Operator,
    IReadOnlyCollection<int> Options,
    string? IllustrationUrl)
{
    public static MathExerciseResponse FromExercise(MathExercise exercise)
    {
        return new MathExerciseResponse(
            exercise.Id,
            exercise.ActivityId,
            exercise.QuestionText,
            exercise.LeftNumber,
            exercise.RightNumber,
            exercise.Operator.ToString(),
            JsonSerializer.Deserialize<int[]>(exercise.OptionsJson) ?? [],
            exercise.IllustrationUrl);
    }
}

public sealed record SubmitAnswerResponse(
    Guid ExerciseId,
    bool IsCorrect,
    int CorrectAnswer,
    string FeedbackMessage,
    int Points,
    int Stars);
