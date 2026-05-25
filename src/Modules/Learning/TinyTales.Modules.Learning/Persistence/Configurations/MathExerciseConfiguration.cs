using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TinyTales.Modules.Learning.Domain;

namespace TinyTales.Modules.Learning.Persistence.Configurations;

internal sealed class MathExerciseConfiguration : IEntityTypeConfiguration<MathExercise>
{
    public void Configure(EntityTypeBuilder<MathExercise> builder)
    {
        builder.ToTable("math_exercises");

        builder.HasKey(exercise => exercise.Id);

        builder.Property(exercise => exercise.QuestionText).HasMaxLength(500).IsRequired();
        builder.Property(exercise => exercise.Operator).HasConversion<string>().HasMaxLength(64).IsRequired();
        builder.Property(exercise => exercise.OptionsJson).HasColumnType("jsonb").IsRequired();
        builder.Property(exercise => exercise.IllustrationUrl).HasMaxLength(1000);

        builder.HasIndex(exercise => exercise.ActivityId);
        builder.HasIndex(exercise => new { exercise.ActivityId, exercise.Operator });
    }
}
