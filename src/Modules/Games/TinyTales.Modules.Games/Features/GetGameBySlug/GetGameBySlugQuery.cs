using TinyTales.Modules.Games.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Games.Features.GetGameBySlug;

public sealed record GetGameBySlugQuery(string Slug) : IQuery<GameResponse>;
