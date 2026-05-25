using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TinyTales.Modules.Learning.Domain;

namespace TinyTales.Modules.Learning.Persistence.Configurations;

internal sealed class LearningActivityConfiguration : IEntityTypeConfiguration<LearningActivity>
{
    public void Configure(EntityTypeBuilder<LearningActivity> builder)
    {
        builder.ToTable("learning_activities");

        builder.HasKey(activity => activity.Id);

        builder.Property(activity => activity.Title).HasMaxLength(200).IsRequired();
        builder.Property(activity => activity.Slug).HasMaxLength(220).IsRequired();
        builder.Property(activity => activity.ActivityType).HasConversion<string>().HasMaxLength(64).IsRequired();
        builder.Property(activity => activity.DifficultyLevel).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(activity => activity.IsPublished).IsRequired();

        builder.HasIndex(activity => activity.Slug).IsUnique();
        builder.HasIndex(activity => new { activity.IsPublished, activity.ActivityType });

        builder.HasMany(activity => activity.Exercises)
            .WithOne(exercise => exercise.Activity)
            .HasForeignKey(exercise => exercise.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
