using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Domain;
using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Modules.Stories.Infrastructure;
using TinyTales.Modules.Stories.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Stories.Features.CreateStory;

internal sealed class CreateStoryHandler : IRequestHandler<CreateStoryCommand, StoryDetailsResponse>
{
    private readonly StoriesDbContext _dbContext;

    public CreateStoryHandler(StoriesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StoryDetailsResponse> Handle(CreateStoryCommand request, CancellationToken cancellationToken)
    {
        var slug = SlugGenerator.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);

        var slugExists = await _dbContext.Stories.AnyAsync(story => story.Slug == slug, cancellationToken);
        if (slugExists)
        {
            throw new ConflictException($"A story with slug '{slug}' already exists.");
        }

        var now = DateTimeOffset.UtcNow;
        var story = Story.Create(
            request.Title,
            slug,
            request.Description,
            request.Content,
            request.CoverImageUrl,
            request.AgeFrom,
            request.AgeTo,
            request.ReadingLevel,
            request.Language,
            now);

        story.ReplaceIllustrations(request.Illustrations.Select(illustration =>
            new StoryIllustration(story.Id, illustration.ImageUrl, illustration.Caption, illustration.DisplayOrder)));

        var tags = await StoryTagLoader.GetOrCreateTagsAsync(_dbContext, request.Tags, cancellationToken);
        story.ReplaceTags(tags);

        _dbContext.Stories.Add(story);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return StoryDetailsResponse.FromStory(story);
    }
}
