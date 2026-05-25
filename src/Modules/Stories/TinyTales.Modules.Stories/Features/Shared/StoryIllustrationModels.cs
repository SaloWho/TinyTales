namespace TinyTales.Modules.Stories.Features.Shared;

public sealed record StoryIllustrationRequest(
    string ImageUrl,
    string? Caption,
    int DisplayOrder);

public sealed record StoryIllustrationResponse(
    Guid Id,
    string ImageUrl,
    string? Caption,
    int DisplayOrder);
