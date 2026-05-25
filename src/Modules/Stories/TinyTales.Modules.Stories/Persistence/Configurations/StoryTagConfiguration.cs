using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TinyTales.Modules.Stories.Domain;

namespace TinyTales.Modules.Stories.Persistence.Configurations;

internal sealed class StoryTagConfiguration : IEntityTypeConfiguration<StoryTag>
{
    public void Configure(EntityTypeBuilder<StoryTag> builder)
    {
        builder.ToTable("story_tags");

        builder.HasKey(tag => tag.Id);

        builder.Property(tag => tag.Name).HasMaxLength(80).IsRequired();

        builder.HasIndex(tag => tag.Name).IsUnique();
    }
}
