using Domain.Games;

namespace Domain.Genres;

public class Genre
{
    public GenreId Id { get; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; }

    public ICollection<GameGenre>? GameGenres { get; } = null;

    private Genre(GenreId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static Genre New(GenreId id, string name)
        => new(id, name, DateTime.UtcNow);
}