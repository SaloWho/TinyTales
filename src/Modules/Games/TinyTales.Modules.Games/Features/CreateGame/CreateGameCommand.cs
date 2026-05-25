using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Games.Features.CreateGame;

public sealed record CreateGameCommand(
    string Title,
    string? Slug,
    string Description,
    string GameType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    string? ThumbnailUrl,
    string Instructions) : ICommand<GameResponse>;
