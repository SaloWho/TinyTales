using FluentValidation;
using FluentValidation.Results;
using TinyTales.Modules.Learning.Domain;

namespace TinyTales.Modules.Learning.Infrastructure;

internal static class LearningEnumParser
{
    public static ActivityType ParseActivityType(string value)
    {
        if (Enum.TryParse<ActivityType>(value, ignoreCase: true, out var activityType) &&
            Enum.IsDefined(activityType))
        {
            return activityType;
        }

        throw new ValidationException(
        [
            new ValidationFailure(nameof(ActivityType), $"'{value}' is not a supported activity type.")
        ]);
    }

    public static DifficultyLevel ParseDifficultyLevel(string value)
    {
        if (Enum.TryParse<DifficultyLevel>(value, ignoreCase: true, out var difficultyLevel) &&
            Enum.IsDefined(difficultyLevel))
        {
            return difficultyLevel;
        }

        throw new ValidationException(
        [
            new ValidationFailure(nameof(DifficultyLevel), $"'{value}' is not a supported difficulty level.")
        ]);
    }
}
