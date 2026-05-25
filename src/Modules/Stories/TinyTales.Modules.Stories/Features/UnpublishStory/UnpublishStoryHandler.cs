using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Modules.Stories.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Stories.Features.UnpublishStory;

internal sealed class UnpublishStoryHandler : IRequestHandler<UnpublishStoryCommand, StoryDetailsResponse>
{
    private readonly StoriesDbContext _dbContext;

    public UnpublishStoryHandler(StoriesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StoryDetailsResponse> Handle(UnpublishStoryCommand request, CancellationToken cancellationToken)
    {
        var story = await _dbContext.Stories
            .Include(item => item.Illustrations)
            .Include(item => item.Tags)
            .FirstOrDefaultAsync(item => item.Id == request.StoryId, cancellationToken);

        if (story is null)
        {
            throw new NotFoundException($"Story '{request.StoryId}' was not found.");
        }

        story.Unpublish(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return StoryDetailsResponse.FromStory(story);
    }
}
