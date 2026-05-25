using FluentValidation;

namespace TinyTales.Modules.Learning.Features.SubmitAnswer;

internal sealed class SubmitAnswerCommandValidator : AbstractValidator<SubmitAnswerCommand>
{
    public SubmitAnswerCommandValidator()
    {
        RuleFor(command => command.ExerciseId).NotEmpty();
        RuleFor(command => command.Answer).InclusiveBetween(-100, 100);
    }
}
