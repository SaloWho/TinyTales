using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TinyTales.Modules.Stories.Domain;

namespace TinyTales.Modules.Stories.Persistence.Configurations;

internal sealed class StoryConfiguration : IEntityTypeConfiguration<Story>
{
    public void Configure(EntityTypeBuilder<Story> builder)
    {
        builder.ToTable("stories");

        builder.HasKey(story => story.Id);

        builder.Property(story => story.Title).HasMaxLength(200).IsRequired();
        builder.Property(story => story.Slug).HasMaxLength(220).IsRequired();
        builder.Property(story => story.Description).HasMaxLength(1000).IsRequired();
        builder.Property(story => story.Content).IsRequired();
        builder.Property(story => story.CoverImageUrl).HasMaxLength(1000);
        builder.Property(story => story.ReadingLevel).HasMaxLength(80).IsRequired();
        builder.Property(story => story.Language).HasMaxLength(16).IsRequired();
        builder.Property(story => story.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(story => story.CreatedAt).IsRequired();
        builder.Property(story => story.UpdatedAt).IsRequired();

        builder.HasIndex(story => story.Slug).IsUnique();
        builder.HasIndex(story => new { story.Status, story.Language });

        builder.HasMany(story => story.Illustrations)
            .WithOne(illustration => illustration.Story)
            .HasForeignKey(illustration => illustration.StoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(story => story.Tags)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "StoryTagAssignment",
                right => right.HasOne<StoryTag>().WithMany().HasForeignKey("TagId").OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Story>().WithMany().HasForeignKey("StoryId").OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("story_tag_assignments");
                    join.HasKey("StoryId", "TagId");
                    join.IndexerProperty<Guid>("StoryId").HasColumnName("story_id");
                    join.IndexerProperty<Guid>("TagId").HasColumnName("tag_id");
                });
    }
}
