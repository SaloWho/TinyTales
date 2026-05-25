using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Domain;
using TinyTales.Modules.Stories.Persistence;

namespace TinyTales.Modules.Stories.Features.Shared;

internal static class StoryTagLoader
{
    public static async Task<List<StoryTag>> GetOrCreateTagsAsync(
        StoriesDbContext dbContext,
        IEnumerable<string> tagNames,
        CancellationToken cancellationToken)
    {
        var normalizedNames = tagNames
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(StoryTag.NormalizeName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name)
            .ToArray();

        if (normalizedNames.Length == 0)
        {
            return [];
        }

        var existingTags = await dbContext.StoryTags
            .Where(tag => normalizedNames.Contains(tag.Name))
            .ToListAsync(cancellationToken);

        var existingNames = existingTags.Select(tag => tag.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var newTags = normalizedNames
            .Where(name => !existingNames.Contains(name))
            .Select(name => new StoryTag(name))
            .ToArray();

        dbContext.StoryTags.AddRange(newTags);
        existingTags.AddRange(newTags);

        return existingTags.OrderBy(tag => tag.Name).ToList();
    }
}
