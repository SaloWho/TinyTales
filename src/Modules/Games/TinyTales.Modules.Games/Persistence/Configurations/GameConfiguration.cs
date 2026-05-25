using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TinyTales.Modules.Games.Domain;

namespace TinyTales.Modules.Games.Persistence.Configurations;

internal sealed class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("games");

        builder.HasKey(game => game.Id);

        builder.Property(game => game.Title).HasMaxLength(200).IsRequired();
        builder.Property(game => game.Slug).HasMaxLength(220).IsRequired();
        builder.Property(game => game.Description).HasMaxLength(1000).IsRequired();
        builder.Property(game => game.GameType).HasConversion<string>().HasMaxLength(64).IsRequired();
        builder.Property(game => game.DifficultyLevel).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(game => game.ThumbnailUrl).HasMaxLength(1000);
        builder.Property(game => game.Instructions).HasMaxLength(4000).IsRequired();
        builder.Property(game => game.IsPublished).IsRequired();
        builder.Property(game => game.CreatedAt).IsRequired();
        builder.Property(game => game.UpdatedAt).IsRequired();

        builder.HasIndex(game => game.Slug).IsUnique();
        builder.HasIndex(game => new { game.IsPublished, game.GameType });
        builder.HasIndex(game => new { game.IsPublished, game.DifficultyLevel });
    }
}
