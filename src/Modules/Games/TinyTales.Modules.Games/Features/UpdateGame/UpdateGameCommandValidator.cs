using FluentValidation;
using TinyTales.Modules.Games.Domain;

namespace TinyTales.Modules.Games.Features.UpdateGame;

internal sealed class UpdateGameCommandValidator : AbstractValidator<UpdateGameCommand>
{
    public UpdateGameCommandValidator()
    {
        RuleFor(command => command.GameId).NotEmpty();
        RuleFor(command => command.Title).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Slug).MaximumLength(220);
        RuleFor(command => command.Description).NotEmpty().MaximumLength(1000);
        RuleFor(command => command.GameType)
            .NotEmpty()
            .Must(value => Enum.TryParse<GameType>(value, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
            .WithMessage("GameType must be one of: PaintDrawing, ShapeMatching, Counting, Puzzle, Addition, Subtraction.");
        RuleFor(command => command.DifficultyLevel)
            .NotEmpty()
            .Must(value => Enum.TryParse<DifficultyLevel>(value, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
            .WithMessage("DifficultyLevel must be one of: Easy, Medium, Hard.");
        RuleFor(command => command.AgeFrom).InclusiveBetween(0, 18);
        RuleFor(command => command.AgeTo).InclusiveBetween(0, 18).GreaterThanOrEqualTo(command => command.AgeFrom);
        RuleFor(command => command.ThumbnailUrl).MaximumLength(1000);
        RuleFor(command => command.Instructions).NotEmpty().MaximumLength(4000);
    }
}
