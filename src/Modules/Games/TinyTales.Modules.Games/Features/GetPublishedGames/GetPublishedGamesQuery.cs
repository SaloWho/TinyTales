using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Games.Features.GetPublishedGames;

public sealed record GetPublishedGamesQuery(
    int Page,
    int PageSize,
    string? DifficultyLevel,
    int? Age) : IQuery<PagedResult<GameSummaryResponse>>;
