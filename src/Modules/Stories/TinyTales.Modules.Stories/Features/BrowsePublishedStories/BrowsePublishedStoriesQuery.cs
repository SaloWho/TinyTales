using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Stories.Features.BrowsePublishedStories;

public sealed record BrowsePublishedStoriesQuery(
    int Page,
    int PageSize,
    string? Tag,
    string? Language,
    int? Age) : IQuery<PagedResult<StorySummaryResponse>>;
