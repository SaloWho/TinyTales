using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Domain;
using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Modules.Stories.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Stories.Features.GetStoryBySlug;

internal sealed class GetStoryBySlugHandler : IRequestHandler<GetStoryBySlugQuery, StoryDetailsResponse>
{
    private readonly StoriesDbContext _dbContext;

    public GetStoryBySlugHandler(StoriesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StoryDetailsResponse> Handle(GetStoryBySlugQuery request, CancellationToken cancellationToken)
    {
        var story = await _dbContext.Stories
            .AsNoTracking()
            .Include(item => item.Illustrations)
            .Include(item => item.Tags)
            .FirstOrDefaultAsync(item => item.Slug == request.Slug && item.Status == StoryStatus.Published, cancellationToken);

        if (story is null)
        {
            throw new NotFoundException($"Published story '{request.Slug}' was not found.");
        }

        return StoryDetailsResponse.FromStory(story);
    }
}
