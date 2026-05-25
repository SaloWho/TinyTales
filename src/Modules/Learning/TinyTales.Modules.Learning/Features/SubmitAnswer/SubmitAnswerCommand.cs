using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Learning.Features.SubmitAnswer;

public sealed record SubmitAnswerCommand(
    Guid ExerciseId,
    int Answer) : ICommand<SubmitAnswerResponse>;
