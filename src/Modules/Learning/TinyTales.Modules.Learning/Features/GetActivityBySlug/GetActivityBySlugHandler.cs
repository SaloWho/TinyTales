using MediatR;
using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Modules.Learning.Persistence;
using TinyTales.Shared.Exceptions;

namespace TinyTales.Modules.Learning.Features.GetActivityBySlug;

internal sealed class GetActivityBySlugHandler : IRequestHandler<GetActivityBySlugQuery, LearningActivityDetailsResponse>
{
    private readonly LearningDbContext _dbContext;

    public GetActivityBySlugHandler(LearningDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<LearningActivityDetailsResponse> Handle(GetActivityBySlugQuery request, CancellationToken cancellationToken)
    {
        var activity = await _dbContext.LearningActivities
            .AsNoTracking()
            .Include(item => item.Exercises)
            .FirstOrDefaultAsync(item => item.Slug == request.Slug && item.IsPublished, cancellationToken);

        if (activity is null)
        {
            throw new NotFoundException($"Published learning activity '{request.Slug}' was not found.");
        }

        return LearningActivityDetailsResponse.FromActivity(activity);
    }
}
