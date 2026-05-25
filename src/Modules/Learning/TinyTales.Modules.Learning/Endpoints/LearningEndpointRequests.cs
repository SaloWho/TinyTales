namespace TinyTales.Modules.Learning.Endpoints;

public sealed record CreateActivityRequest(
    string Title,
    string? Slug,
    string ActivityType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    bool IsPublished);

public sealed record GenerateExerciseRequest(string? IllustrationUrl);

public sealed record SubmitAnswerRequest(int Answer);
