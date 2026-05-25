using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Domain;
using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Modules.Stories.Infrastructure;
using TinyTales.Modules.Stories.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Stories.Features.UpdateStory;

internal sealed class UpdateStoryHandler : IRequestHandler<UpdateStoryCommand, StoryDetailsResponse>
{
    private readonly StoriesDbContext _dbContext;

    public UpdateStoryHandler(StoriesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StoryDetailsResponse> Handle(UpdateStoryCommand request, CancellationToken cancellationToken)
    {
        var story = await _dbContext.Stories
            .Include(item => item.Illustrations)
            .Include(item => item.Tags)
            .FirstOrDefaultAsync(item => item.Id == request.StoryId, cancellationToken);

        if (story is null)
        {
            throw new NotFoundException($"Story '{request.StoryId}' was not found.");
        }

        var slug = SlugGenerator.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        var slugExists = await _dbContext.Stories
            .AnyAsync(item => item.Id != story.Id && item.Slug == slug, cancellationToken);

        if (slugExists)
        {
            throw new ConflictException($"A story with slug '{slug}' already exists.");
        }

        story.Update(
            request.Title,
            slug,
            request.Description,
            request.Content,
            request.CoverImageUrl,
            request.AgeFrom,
            request.AgeTo,
            request.ReadingLevel,
            request.Language,
            DateTimeOffset.UtcNow);

        story.ReplaceIllustrations(request.Illustrations.Select(illustration =>
            new StoryIllustration(story.Id, illustration.ImageUrl, illustration.Caption, illustration.DisplayOrder)));

        var tags = await StoryTagLoader.GetOrCreateTagsAsync(_dbContext, request.Tags, cancellationToken);
        story.ReplaceTags(tags);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return StoryDetailsResponse.FromStory(story);
    }
}
