using Domain.Games;
using Domain.Genres;

namespace Application.Games.Exceptions;

public abstract class GameException(GameId gameId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public GameId GameId { get; } = gameId;
}

public class GameAlreadyExistsException(GameId gameId)
    : GameException(gameId, $"Game already exists under id {gameId}");

public class GameNotFoundException(GameId gameId)
    : GameException(gameId, $"Game not found under id {gameId}");

public class GameGenresNotFoundException(GameId gameId, IReadOnlyList<GenreId> missingGenreIds)
    : GameException(gameId, $"Genres not found: {string.Join(", ", missingGenreIds)}")
{
    public IReadOnlyList<GenreId> MissingGenreIds { get; } = missingGenreIds;
}

public class GameUnhandledException(GameId gameId, Exception? innerException = null)
    : GameException(gameId, $"Unhandled exception for game under id {gameId}", innerException);