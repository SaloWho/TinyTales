using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Stories.Features.GetStoryBySlug;

public sealed record GetStoryBySlugQuery(string Slug) : IQuery<StoryDetailsResponse>;
