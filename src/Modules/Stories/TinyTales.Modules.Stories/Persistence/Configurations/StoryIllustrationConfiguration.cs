using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TinyTales.Modules.Stories.Domain;

namespace TinyTales.Modules.Stories.Persistence.Configurations;

internal sealed class StoryIllustrationConfiguration : IEntityTypeConfiguration<StoryIllustration>
{
    public void Configure(EntityTypeBuilder<StoryIllustration> builder)
    {
        builder.ToTable("story_illustrations");

        builder.HasKey(illustration => illustration.Id);

        builder.Property(illustration => illustration.ImageUrl).HasMaxLength(1000).IsRequired();
        builder.Property(illustration => illustration.Caption).HasMaxLength(500);
        builder.Property(illustration => illustration.DisplayOrder).IsRequired();

        builder.HasIndex(illustration => new { illustration.StoryId, illustration.DisplayOrder });
    }
}
