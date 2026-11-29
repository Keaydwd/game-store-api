using Domain.Genres;

namespace Domain.Games;

public class GameGenre
{
    public GameId GameId { get; }
    public GenreId GenreId { get; }

    public Game? Game { get; } = null;
    public Genre? Genre { get; } = null;

    private GameGenre(GameId gameId, GenreId genreId)
    {
        GameId = gameId;
        GenreId = genreId;
    }

    public static GameGenre New(GameId gameId, GenreId genreId)
        => new(gameId, genreId);
}