using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Modules.Stories.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Stories.Features.PublishStory;

internal sealed class PublishStoryHandler : IRequestHandler<PublishStoryCommand, StoryDetailsResponse>
{
    private readonly StoriesDbContext _dbContext;

    public PublishStoryHandler(StoriesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StoryDetailsResponse> Handle(PublishStoryCommand request, CancellationToken cancellationToken)
    {
        var story = await _dbContext.Stories
            .Include(item => item.Illustrations)
            .Include(item => item.Tags)
            .FirstOrDefaultAsync(item => item.Id == request.StoryId, cancellationToken);

        if (story is null)
        {
            throw new NotFoundException($"Story '{request.StoryId}' was not found.");
        }

        story.Publish(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return StoryDetailsResponse.FromStory(story);
    }
}
