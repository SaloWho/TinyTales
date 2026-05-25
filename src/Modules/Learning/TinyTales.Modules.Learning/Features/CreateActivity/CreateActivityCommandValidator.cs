using FluentValidation;
using TinyTales.Modules.Learning.Domain;

namespace TinyTales.Modules.Learning.Features.CreateActivity;

internal sealed class CreateActivityCommandValidator : AbstractValidator<CreateActivityCommand>
{
    public CreateActivityCommandValidator()
    {
        RuleFor(command => command.Title).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Slug).MaximumLength(220);
        RuleFor(command => command.ActivityType)
            .NotEmpty()
            .Must(value => Enum.TryParse<ActivityType>(value, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
            .WithMessage("ActivityType must be one of: Addition, Subtraction, CountObjects, MatchNumberToQuantity, CompareNumbers.");
        RuleFor(command => command.DifficultyLevel)
            .NotEmpty()
            .Must(value => Enum.TryParse<DifficultyLevel>(value, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
            .WithMessage("DifficultyLevel must be one of: Easy, Medium, Hard.");
        RuleFor(command => command.AgeFrom).InclusiveBetween(0, 18);
        RuleFor(command => command.AgeTo).InclusiveBetween(0, 18).GreaterThanOrEqualTo(command => command.AgeFrom);
    }
}
