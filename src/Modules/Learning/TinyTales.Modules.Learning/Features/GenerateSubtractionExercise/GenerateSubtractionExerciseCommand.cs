using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Learning.Features.GenerateSubtractionExercise;

public sealed record GenerateSubtractionExerciseCommand(
    Guid ActivityId,
    string? IllustrationUrl) : ICommand<MathExerciseResponse>;
