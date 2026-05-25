using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Modules.Games.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Games.Features.UnpublishGame;

internal sealed class UnpublishGameHandler : IRequestHandler<UnpublishGameCommand, GameResponse>
{
    private readonly GamesDbContext _dbContext;

    public UnpublishGameHandler(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GameResponse> Handle(UnpublishGameCommand request, CancellationToken cancellationToken)
    {
        var game = await _dbContext.Games.FirstOrDefaultAsync(item => item.Id == request.GameId, cancellationToken);
        if (game is null)
        {
            throw new NotFoundException($"Game '{request.GameId}' was not found.");
        }

        game.Unpublish(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return GameResponse.FromGame(game);
    }
}
