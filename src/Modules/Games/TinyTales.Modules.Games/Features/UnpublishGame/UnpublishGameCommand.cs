using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Games.Features.UnpublishGame;

public sealed record UnpublishGameCommand(Guid GameId) : ICommand<GameResponse>;
