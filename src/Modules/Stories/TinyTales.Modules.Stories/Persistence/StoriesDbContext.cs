using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Stories.Domain;

namespace TinyTales.Modules.Stories.Persistence;

public sealed class StoriesDbContext : DbContext
{
    public StoriesDbContext(DbContextOptions<StoriesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Story> Stories => Set<Story>();

    public DbSet<StoryIllustration> StoryIllustrations => Set<StoryIllustration>();

    public DbSet<StoryTag> StoryTags => Set<StoryTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(StoriesSchema.Name);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoriesDbContext).Assembly);
    }
}
