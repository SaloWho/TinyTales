using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Games.Domain;

namespace TinyTales.Modules.Games.Persistence;

public sealed class GamesDbContext : DbContext
{
    public GamesDbContext(DbContextOptions<GamesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(GamesSchema.Name);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GamesDbContext).Assembly);
    }
}
