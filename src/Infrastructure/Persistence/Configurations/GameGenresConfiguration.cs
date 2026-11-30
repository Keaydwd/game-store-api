using Domain.Games;
using Domain.Genres;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class GameGenresConfiguration : IEntityTypeConfiguration<GameGenre>
{
    public void Configure(EntityTypeBuilder<GameGenre> builder)
    {
        builder.HasKey(x => new { x.GameId, x.GenreId });

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.GameGenres)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_game_genres_games_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.GenreId).HasConversion(x => x.Value, x => new GenreId(x));
        builder.HasOne(x => x.Genre)
            .WithMany(x => x.GameGenres)
            .HasForeignKey(x => x.GenreId)
            .HasConstraintName("fk_game_genres_genres_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}