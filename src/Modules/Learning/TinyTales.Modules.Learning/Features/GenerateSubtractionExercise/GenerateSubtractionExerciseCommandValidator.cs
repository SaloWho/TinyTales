using FluentValidation;

namespace TinyTales.Modules.Learning.Features.GenerateSubtractionExercise;

internal sealed class GenerateSubtractionExerciseCommandValidator : AbstractValidator<GenerateSubtractionExerciseCommand>
{
    public GenerateSubtractionExerciseCommandValidator()
    {
        RuleFor(command => command.ActivityId).NotEmpty();
        RuleFor(command => command.IllustrationUrl).MaximumLength(1000);
    }
}
