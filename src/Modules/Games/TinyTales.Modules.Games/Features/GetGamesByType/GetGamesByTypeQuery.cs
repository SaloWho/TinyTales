using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Games.Features.GetGamesByType;

public sealed record GetGamesByTypeQuery(
    string GameType,
    int Page,
    int PageSize,
    int? Age) : IQuery<PagedResult<GameSummaryResponse>>;
