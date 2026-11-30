using Domain.Games;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class GamesConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new GameId(x));

        builder.Property(x => x.Title)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.HasIndex(x => x.Title).IsUnique();

        builder.Property(x => x.Description)
            .HasColumnType("varchar(500)")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .IsRequired(false);

        builder.OwnsOne(x => x.Details, detailsBuilder =>
        {
            detailsBuilder.ToJson("details");

            detailsBuilder.Property(x => x.Developer).HasJsonPropertyName("developer");
            detailsBuilder.Property(x => x.ReleaseYear).HasJsonPropertyName("release_year");
            detailsBuilder.Property(x => x.Price).HasJsonPropertyName("price");
        });

        builder.Navigation(x => x.Details).IsRequired();
    }
}