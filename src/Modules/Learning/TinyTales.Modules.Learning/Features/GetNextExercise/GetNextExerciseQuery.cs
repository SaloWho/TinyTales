using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Learning.Features.GetNextExercise;

public sealed record GetNextExerciseQuery(string ActivitySlug) : IQuery<MathExerciseResponse>;
