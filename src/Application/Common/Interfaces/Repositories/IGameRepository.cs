using Domain.Games;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IGameRepository
{
    Task<Option<Game>> GetById(GameId id, CancellationToken cancellationToken);
    Task<Option<Game>> GetByTitle(string title, CancellationToken cancellationToken);
    Task<Game> Add(Game game, CancellationToken cancellationToken);
    Task<Game> Update(Game game, CancellationToken cancellationToken);
    Task<Game> Delete(Game game, CancellationToken cancellationToken);
}