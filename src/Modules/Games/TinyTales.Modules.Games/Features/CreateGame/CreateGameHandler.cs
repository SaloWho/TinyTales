using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Games.Domain;
using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Modules.Games.Infrastructure;
using TinyTales.Modules.Games.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Games.Features.CreateGame;

internal sealed class CreateGameHandler : IRequestHandler<CreateGameCommand, GameResponse>
{
    private readonly GamesDbContext _dbContext;

    public CreateGameHandler(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GameResponse> Handle(CreateGameCommand request, CancellationToken cancellationToken)
    {
        var slug = SlugGenerator.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);

        var slugExists = await _dbContext.Games.AnyAsync(game => game.Slug == slug, cancellationToken);
        if (slugExists)
        {
            throw new ConflictException($"A game with slug '{slug}' already exists.");
        }

        var game = Game.Create(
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

        _dbContext.Games.Add(game);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return GameResponse.FromGame(game);
    }
}
