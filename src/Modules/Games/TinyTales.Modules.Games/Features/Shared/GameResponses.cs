using TinyTales.Modules.Games.Domain;

namespace TinyTales.Modules.Games.Features.Shared;

public sealed record GameResponse(
    Guid Id,
    string Title,
    string Slug,
    string Description,
    string GameType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    string? ThumbnailUrl,
    string Instructions,
    bool IsPublished,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static GameResponse FromGame(Game game)
    {
        return new GameResponse(
            game.Id,
            game.Title,
            game.Slug,
            game.Description,
            game.GameType.ToString(),
            game.DifficultyLevel.ToString(),
            game.AgeFrom,
            game.AgeTo,
            game.ThumbnailUrl,
            game.Instructions,
            game.IsPublished,
            game.CreatedAt,
            game.UpdatedAt);
    }
}

public sealed record GameSummaryResponse(
    Guid Id,
    string Title,
    string Slug,
    string Description,
    string GameType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    string? ThumbnailUrl);

public sealed record PagedResult<T>(
    IReadOnlyCollection<T> Items,
    int Page,
    int PageSize,
    int TotalCount);
