using FluentValidation;

namespace TinyTales.Modules.Learning.Features.GenerateAdditionExercise;

internal sealed class GenerateAdditionExerciseCommandValidator : AbstractValidator<GenerateAdditionExerciseCommand>
{
    public GenerateAdditionExerciseCommandValidator()
    {
        RuleFor(command => command.ActivityId).NotEmpty();
        RuleFor(command => command.IllustrationUrl).MaximumLength(1000);
    }
}
