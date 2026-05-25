using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Learning.Features.GenerateAdditionExercise;

public sealed record GenerateAdditionExerciseCommand(
    Guid ActivityId,
    string? IllustrationUrl) : ICommand<MathExerciseResponse>;
