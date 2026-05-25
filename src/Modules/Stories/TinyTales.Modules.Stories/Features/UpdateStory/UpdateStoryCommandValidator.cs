using FluentValidation;

namespace TinyTales.Modules.Stories.Features.UpdateStory;

internal sealed class UpdateStoryCommandValidator : AbstractValidator<UpdateStoryCommand>
{
    public UpdateStoryCommandValidator()
    {
        RuleFor(command => command.StoryId).NotEmpty();
        RuleFor(command => command.Title).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Slug).MaximumLength(220);
        RuleFor(command => command.Description).NotEmpty().MaximumLength(1000);
        RuleFor(command => command.Content).NotEmpty();
        RuleFor(command => command.CoverImageUrl).MaximumLength(1000);
        RuleFor(command => command.AgeFrom).InclusiveBetween(0, 18);
        RuleFor(command => command.AgeTo).InclusiveBetween(0, 18).GreaterThanOrEqualTo(command => command.AgeFrom);
        RuleFor(command => command.ReadingLevel).NotEmpty().MaximumLength(80);
        RuleFor(command => command.Language).NotEmpty().MaximumLength(16);
        RuleForEach(command => command.Illustrations).ChildRules(illustration =>
        {
            illustration.RuleFor(item => item.ImageUrl).NotEmpty().MaximumLength(1000);
            illustration.RuleFor(item => item.Caption).MaximumLength(500);
            illustration.RuleFor(item => item.DisplayOrder).GreaterThanOrEqualTo(0);
        });
        RuleForEach(command => command.Tags).NotEmpty().MaximumLength(80);
    }
}
