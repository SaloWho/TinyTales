using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Modules.Games.Infrastructure;
using TinyTales.Modules.Games.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Games.Features.UpdateGame;

internal sealed class UpdateGameHandler : IRequestHandler<UpdateGameCommand, GameResponse>
{
    private readonly GamesDbContext _dbContext;

    public UpdateGameHandler(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GameResponse> Handle(UpdateGameCommand request, CancellationToken cancellationToken)
    {
        var game = await _dbContext.Games.FirstOrDefaultAsync(item => item.Id == request.GameId, cancellationToken);
        if (game is null)
        {
            throw new NotFoundException($"Game '{request.GameId}' was not found.");
        }

        var slug = SlugGenerator.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        var slugExists = await _dbContext.Games
            .AnyAsync(item => item.Id != game.Id && item.Slug == slug, cancellationToken);

        if (slugExists)
        {
            throw new ConflictException($"A game with slug '{slug}' already exists.");
        }

        game.Update(
            request.Title,
            slug,
            request.Description,
            GameEnumParser.ParseGameType(request.GameType),
            GameEnumParser.ParseDifficultyLevel(request.DifficultyLevel),
            request.AgeFrom,
            request.AgeTo,
            request.ThumbnailUrl,
            request.Instructions,
            DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return GameResponse.FromGame(game);
    }
}
