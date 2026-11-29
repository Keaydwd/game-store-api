namespace Domain.Games;

public class Game
{
    public GameId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    public GameDetails Details { get; private set; } = GameDetails.Empty();

    public ICollection<GameGenre>? GameGenres { get; } = [];
    public ICollection<GameImage>? Images { get; } = [];

    private Game(GameId id, string title, string description, DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        CreatedAt = createdAt;
    }

    public static Game New(GameId id, string title, string description, GameDetails details)
        => new(id, title, description, DateTime.UtcNow)
        {
            Details = details
        };

    public void UpdateDetails(string title, string description, GameDetails details)
    {
        Title = title;
        Description = description;
        Details = details;
        UpdatedAt = DateTime.UtcNow;
    }
}