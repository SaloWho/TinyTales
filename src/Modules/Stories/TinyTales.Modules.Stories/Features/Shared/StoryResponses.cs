using TinyTales.Modules.Stories.Domain;

namespace TinyTales.Modules.Stories.Features.Shared;

public sealed record StorySummaryResponse(
    Guid Id,
    string Title,
    string Slug,
    string Description,
    string? CoverImageUrl,
    int AgeFrom,
    int AgeTo,
    string ReadingLevel,
    string Language,
    string Status,
    DateTimeOffset? PublishedAt,
    IReadOnlyCollection<string> Tags);

public sealed record StoryDetailsResponse(
    Guid Id,
    string Title,
    string Slug,
    string Description,
    string Content,
    string? CoverImageUrl,
    int AgeFrom,
    int AgeTo,
    string ReadingLevel,
    string Language,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? PublishedAt,
    IReadOnlyCollection<StoryIllustrationResponse> Illustrations,
    IReadOnlyCollection<string> Tags)
{
    public static StoryDetailsResponse FromStory(Story story)
    {
        return new StoryDetailsResponse(
            story.Id,
            story.Title,
            story.Slug,
            story.Description,
            story.Content,
            story.CoverImageUrl,
            story.AgeFrom,
            story.AgeTo,
            story.ReadingLevel,
            story.Language,
            story.Status.ToString(),
            story.CreatedAt,
            story.UpdatedAt,
            story.PublishedAt,
            story.Illustrations
                .OrderBy(illustration => illustration.DisplayOrder)
                .Select(illustration => new StoryIllustrationResponse(
                    illustration.Id,
                    illustration.ImageUrl,
                    illustration.Caption,
                    illustration.DisplayOrder))
                .ToArray(),
            story.Tags.Select(tag => tag.Name).OrderBy(name => name).ToArray());
    }
}

public sealed record PagedResult<T>(
    IReadOnlyCollection<T> Items,
    int Page,
    int PageSize,
    int TotalCount);
