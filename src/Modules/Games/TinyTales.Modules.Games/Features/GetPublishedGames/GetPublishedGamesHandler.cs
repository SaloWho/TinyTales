using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Modules.Games.Infrastructure;
using TinyTales.Modules.Games.Persistence;

namespace TinyTales.Modules.Games.Features.GetPublishedGames;

internal sealed class GetPublishedGamesHandler : IRequestHandler<GetPublishedGamesQuery, PagedResult<GameSummaryResponse>>
{
    private readonly GamesDbContext _dbContext;

    public GetPublishedGamesHandler(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<GameSummaryResponse>> Handle(GetPublishedGamesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);

        var query = _dbContext.Games
            .AsNoTracking()
            .Where(game => game.IsPublished);

        if (!string.IsNullOrWhiteSpace(request.DifficultyLevel))
        {
            var difficultyLevel = GameEnumParser.ParseDifficultyLevel(request.DifficultyLevel);
            query = query.Where(game => game.DifficultyLevel == difficultyLevel);
        }

        if (request.Age is not null)
        {
            query = query.Where(game => game.AgeFrom <= request.Age && game.AgeTo >= request.Age);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var games = await query
            .OrderBy(game => game.GameType)
            .ThenBy(game => game.DifficultyLevel)
            .ThenBy(game => game.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(game => new GameSummaryResponse(
                game.Id,
                game.Title,
                game.Slug,
                game.Description,
                game.GameType.ToString(),
                game.DifficultyLevel.ToString(),
                game.AgeFrom,
                game.AgeTo,
                game.ThumbnailUrl))
            .ToArrayAsync(cancellationToken);

        return new PagedResult<GameSummaryResponse>(games, page, pageSize, totalCount);
    }
}
