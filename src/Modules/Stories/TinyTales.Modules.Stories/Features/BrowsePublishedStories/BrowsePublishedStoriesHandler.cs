using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Domain;
using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Modules.Stories.Persistence;

namespace TinyTales.Modules.Stories.Features.BrowsePublishedStories;

internal sealed class BrowsePublishedStoriesHandler : IRequestHandler<BrowsePublishedStoriesQuery, PagedResult<StorySummaryResponse>>
{
    private readonly StoriesDbContext _dbContext;

    public BrowsePublishedStoriesHandler(StoriesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<StorySummaryResponse>> Handle(BrowsePublishedStoriesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);

        var query = _dbContext.Stories
            .AsNoTracking()
            .Include(story => story.Tags)
            .Where(story => story.Status == StoryStatus.Published);

        if (!string.IsNullOrWhiteSpace(request.Tag))
        {
            var tag = StoryTag.NormalizeName(request.Tag);
            query = query.Where(story => story.Tags.Any(storyTag => storyTag.Name == tag));
        }

        if (!string.IsNullOrWhiteSpace(request.Language))
        {
            var language = request.Language.Trim().ToLowerInvariant();
            query = query.Where(story => story.Language == language);
        }

        if (request.Age is not null)
        {
            query = query.Where(story => story.AgeFrom <= request.Age && story.AgeTo >= request.Age);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var stories = await query
            .OrderByDescending(story => story.PublishedAt)
            .ThenBy(story => story.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(story => new StorySummaryResponse(
                story.Id,
                story.Title,
                story.Slug,
                story.Description,
                story.CoverImageUrl,
                story.AgeFrom,
                story.AgeTo,
                story.ReadingLevel,
                story.Language,
                story.Status.ToString(),
                story.PublishedAt,
                story.Tags.Select(tag => tag.Name).OrderBy(name => name).ToArray()))
            .ToArrayAsync(cancellationToken);

        return new PagedResult<StorySummaryResponse>(stories, page, pageSize, totalCount);
    }
}
