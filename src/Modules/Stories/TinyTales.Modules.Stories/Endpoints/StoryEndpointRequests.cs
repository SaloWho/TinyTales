using TinyTales.Modules.Stories.Features.Shared;

namespace TinyTales.Modules.Stories.Endpoints;

public sealed record UpsertStoryRequest(
    string Title,
    string? Slug,
    string Description,
    string Content,
    string? CoverImageUrl,
    int AgeFrom,
    int AgeTo,
    string ReadingLevel,
    string Language,
    IReadOnlyCollection<StoryIllustrationRequest>? Illustrations,
    IReadOnlyCollection<string>? Tags);
