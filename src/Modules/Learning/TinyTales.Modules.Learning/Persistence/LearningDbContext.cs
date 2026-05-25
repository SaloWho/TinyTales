using Microsoft.EntityFrameworkCore;
using TinyTales.Modules.Learning.Domain;

namespace TinyTales.Modules.Learning.Persistence;

public sealed class LearningDbContext : DbContext
{
    public LearningDbContext(DbContextOptions<LearningDbContext> options)
        : base(options)
    {
    }

    public DbSet<LearningActivity> LearningActivities => Set<LearningActivity>();

    public DbSet<MathExercise> MathExercises => Set<MathExercise>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(LearningSchema.Name);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LearningDbContext).Assembly);
    }
}
