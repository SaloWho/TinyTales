namespace TinyTales.Modules.Games.Endpoints;

public sealed record UpsertGameRequest(
    string Title,
    string? Slug,
    string Description,
    string GameType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    string? ThumbnailUrl,
    string Instructions);
