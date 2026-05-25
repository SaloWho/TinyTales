using TinyTales.Shared.Domain;

namespace TinyTales.Modules.Learning.Domain;

public sealed class LearningActivity : Entity
{
    private LearningActivity()
    {
    }

    private LearningActivity(
        string title,
        string slug,
        ActivityType activityType,
        DifficultyLevel difficultyLevel,
        int ageFrom,
        int ageTo,
        bool isPublished)
        : base(Guid.NewGuid())
    {
        Title = title.Trim();
        Slug = slug.Trim();
        ActivityType = activityType;
        DifficultyLevel = difficultyLevel;
        AgeFrom = ageFrom;
        AgeTo = ageTo;
        IsPublished = isPublished;
    }

    public string Title { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public ActivityType ActivityType { get; private set; }

    public DifficultyLevel DifficultyLevel { get; private set; }

    public int AgeFrom { get; private set; }

    public int AgeTo { get; private set; }

    public bool IsPublished { get; private set; }

    public List<MathExercise> Exercises { get; private set; } = [];

    public static LearningActivity Create(
        string title,
        string slug,
        ActivityType activityType,
        DifficultyLevel difficultyLevel,
        int ageFrom,
        int ageTo,
        bool isPublished)
    {
        return new LearningActivity(title, slug, activityType, difficultyLevel, ageFrom, ageTo, isPublished);
    }
}
