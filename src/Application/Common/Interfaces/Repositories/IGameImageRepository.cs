using Domain.Games;

namespace Application.Common.Interfaces.Repositories;

public interface IGameImageRepository
{
    Task<GameImage> Add(GameImage gameImage, CancellationToken cancellationToken);
}