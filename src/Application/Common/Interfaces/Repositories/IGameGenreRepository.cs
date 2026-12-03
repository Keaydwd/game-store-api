using Domain.Games;

namespace Application.Common.Interfaces.Repositories;

public interface IGameGenreRepository
{
    Task AddRange(IReadOnlyList<GameGenre> gameGenres, CancellationToken cancellationToken);
}