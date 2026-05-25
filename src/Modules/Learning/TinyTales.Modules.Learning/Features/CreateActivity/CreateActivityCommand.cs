using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Learning.Features.CreateActivity;

public sealed record CreateActivityCommand(
    string Title,
    string? Slug,
    string ActivityType,
    string DifficultyLevel,
    int AgeFrom,
    int AgeTo,
    bool IsPublished) : ICommand<LearningActivityResponse>;
