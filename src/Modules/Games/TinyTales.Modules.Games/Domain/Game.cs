using TinyTales.Shared.Domain;

namespace TinyTales.Modules.Games.Domain;

public sealed class Game : Entity
{
    private Game()
    {
    }

    private Game(
        string title,
        string slug,
        string description,
        GameType gameType,
        DifficultyLevel difficultyLevel,
        int ageFrom,
        int ageTo,
        string? thumbnailUrl,
        string instructions,
        DateTimeOffset createdAt)
        : base(Guid.NewGuid())
    {
        Title = title.Trim();
        Slug = slug.Trim();
        Description = description.Trim();
        GameType = gameType;
        DifficultyLevel = difficultyLevel;
        AgeFrom = ageFrom;
        AgeTo = ageTo;
        ThumbnailUrl = string.IsNullOrWhiteSpace(thumbnailUrl) ? null : thumbnailUrl.Trim();
        Instructions = instructions.Trim();
        IsPublished = false;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public string Title { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public GameType GameType { get; private set; }

    public DifficultyLevel DifficultyLevel { get; private set; }

    public int AgeFrom { get; private set; }

    public int AgeTo { get; private set; }

    public string? ThumbnailUrl { get; private set; }

    public string Instructions { get; private set; } = string.Empty;

    public bool IsPublished { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static Game Create(
        string title,
        string slug,
        string description,
        GameType gameType,
        DifficultyLevel difficultyLevel,
        int ageFrom,
        int ageTo,
        string? thumbnailUrl,
        string instructions,
        DateTimeOffset createdAt)
    {
        return new Game(
            title,
            slug,
            description,
            gameType,
            difficultyLevel,
            ageFrom,
            ageTo,
            thumbnailUrl,
            instructions,
            createdAt);
    }

    public void Update(
        string title,
        string slug,
        string description,
        GameType gameType,
        DifficultyLevel difficultyLevel,
        int ageFrom,
        int ageTo,
        string? thumbnailUrl,
        string instructions,
        DateTimeOffset updatedAt)
    {
        Title = title.Trim();
        Slug = slug.Trim();
        Description = description.Trim();
        GameType = gameType;
        DifficultyLevel = difficultyLevel;
        AgeFrom = ageFrom;
        AgeTo = ageTo;
        ThumbnailUrl = string.IsNullOrWhiteSpace(thumbnailUrl) ? null : thumbnailUrl.Trim();
        Instructions = instructions.Trim();
        UpdatedAt = updatedAt;
    }

    public void Publish(DateTimeOffset publishedAt)
    {
        IsPublished = true;
        UpdatedAt = publishedAt;
    }

    public void Unpublish(DateTimeOffset unpublishedAt)
    {
        IsPublished = false;
        UpdatedAt = unpublishedAt;
    }
}
