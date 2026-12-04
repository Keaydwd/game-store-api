using Application.Common.Interfaces.Repositories;
using Domain.Games;

namespace Infrastructure.Persistence.Repositories;

public class GameImageRepository(ApplicationDbContext context) : IGameImageRepository
{
    public async Task<GameImage> Add(GameImage gameImage, CancellationToken cancellationToken)
    {
        await context.GameImages.AddAsync(gameImage, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return gameImage;
    }
}