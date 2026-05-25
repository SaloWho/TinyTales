using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Modules.Games.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Games.Features.GetGameBySlug;

internal sealed class GetGameBySlugHandler : IRequestHandler<GetGameBySlugQuery, GameResponse>
{
    private readonly GamesDbContext _dbContext;

    public GetGameBySlugHandler(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GameResponse> Handle(GetGameBySlugQuery request, CancellationToken cancellationToken)
    {
        var game = await _dbContext.Games
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Slug == request.Slug && item.IsPublished, cancellationToken);

        if (game is null)
        {
            throw new NotFoundException($"Published game '{request.Slug}' was not found.");
        }

        return GameResponse.FromGame(game);
    }
}
