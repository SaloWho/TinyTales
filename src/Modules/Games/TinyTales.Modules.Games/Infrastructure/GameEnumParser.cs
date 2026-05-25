using FluentValidation;
using FluentValidation.Results;
using TinyTales.Modules.Games.Domain;

namespace TinyTales.Modules.Games.Infrastructure;

internal static class GameEnumParser
{
    public static GameType ParseGameType(string value)
    {
        if (Enum.TryParse<GameType>(value, ignoreCase: true, out var gameType) &&
            Enum.IsDefined(gameType))
        {
            return gameType;
        }

        throw new ValidationException(
        [
            new ValidationFailure(nameof(GameType), $"'{value}' is not a supported game type.")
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
