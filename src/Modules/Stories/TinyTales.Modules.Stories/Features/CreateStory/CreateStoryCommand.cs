using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Stories.Features.CreateStory;

public sealed record CreateStoryCommand(
    string Title,
    string? Slug,
    string Description,
    string Content,
    string? CoverImageUrl,
    int AgeFrom,
    int AgeTo,
    string ReadingLevel,
    string Language,
    IReadOnlyCollection<StoryIllustrationRequest> Illustrations,
    IReadOnlyCollection<string> Tags) : ICommand<StoryDetailsResponse>;
