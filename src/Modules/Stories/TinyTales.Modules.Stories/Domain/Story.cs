using TinyTales.Shared.Domain;

namespace TinyTales.Modules.Stories.Domain;

public sealed class Story : Entity
{
    private Story()
    {
    }

    private Story(
        string title,
        string slug,
        string description,
        string content,
        string? coverImageUrl,
        int ageFrom,
        int ageTo,
        string readingLevel,
        string language,
        DateTimeOffset createdAt)
        : base(Guid.NewGuid())
    {
        Title = title.Trim();
        Slug = slug.Trim();
        Description = description.Trim();
        Content = content.Trim();
        CoverImageUrl = string.IsNullOrWhiteSpace(coverImageUrl) ? null : coverImageUrl.Trim();
        AgeFrom = ageFrom;
        AgeTo = ageTo;
        ReadingLevel = readingLevel.Trim();
        Language = language.Trim().ToLowerInvariant();
        Status = StoryStatus.Draft;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public string Title { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;

    public string? CoverImageUrl { get; private set; }

    public int AgeFrom { get; private set; }

    public int AgeTo { get; private set; }

    public string ReadingLevel { get; private set; } = string.Empty;

    public string Language { get; private set; } = string.Empty;

    public StoryStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public DateTimeOffset? PublishedAt { get; private set; }

    public List<StoryIllustration> Illustrations { get; private set; } = [];

    public List<StoryTag> Tags { get; private set; } = [];

    public static Story Create(
        string title,
        string slug,
        string description,
        string content,
        string? coverImageUrl,
        int ageFrom,
        int ageTo,
        string readingLevel,
        string language,
        DateTimeOffset createdAt)
    {
        return new Story(title, slug, description, content, coverImageUrl, ageFrom, ageTo, readingLevel, language, createdAt);
    }

    public void Update(
        string title,
        string slug,
        string description,
        string content,
        string? coverImageUrl,
        int ageFrom,
        int ageTo,
        string readingLevel,
        string language,
        DateTimeOffset updatedAt)
    {
        Title = title.Trim();
        Slug = slug.Trim();
        Description = description.Trim();
        Content = content.Trim();
        CoverImageUrl = string.IsNullOrWhiteSpace(coverImageUrl) ? null : coverImageUrl.Trim();
        AgeFrom = ageFrom;
        AgeTo = ageTo;
        ReadingLevel = readingLevel.Trim();
        Language = language.Trim().ToLowerInvariant();
        UpdatedAt = updatedAt;
    }

    public void ReplaceIllustrations(IEnumerable<StoryIllustration> illustrations)
    {
        Illustrations.Clear();
        Illustrations.AddRange(illustrations.OrderBy(illustration => illustration.DisplayOrder));
    }

    public void ReplaceTags(IEnumerable<StoryTag> tags)
    {
        Tags.Clear();
        Tags.AddRange(tags);
    }

    public void Publish(DateTimeOffset publishedAt)
    {
        Status = StoryStatus.Published;
        PublishedAt ??= publishedAt;
        UpdatedAt = publishedAt;
    }

    public void Unpublish(DateTimeOffset unpublishedAt)
    {
        Status = StoryStatus.Draft;
        PublishedAt = null;
        UpdatedAt = unpublishedAt;
    }
}
