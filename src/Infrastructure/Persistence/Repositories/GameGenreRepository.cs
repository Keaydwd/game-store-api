using Application.Common.Interfaces.Repositories;
using Domain.Games;

namespace Infrastructure.Persistence.Repositories;

public class GameGenreRepository(ApplicationDbContext context) : IGameGenreRepository
{
    public async Task AddRange(IReadOnlyList<GameGenre> gameGenres, CancellationToken cancellationToken)
    {
        await context.GameGenres.AddRangeAsync(gameGenres, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task RemoveRange(IReadOnlyList<GameGenre> gameGenres, CancellationToken cancellationToken)
    {
        context.GameGenres.RemoveRange(gameGenres);
        await context.SaveChangesAsync(cancellationToken);
    }
}