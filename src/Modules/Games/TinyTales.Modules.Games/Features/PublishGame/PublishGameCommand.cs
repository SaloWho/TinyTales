using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Games.Features.PublishGame;

public sealed record PublishGameCommand(Guid GameId) : ICommand<GameResponse>;
