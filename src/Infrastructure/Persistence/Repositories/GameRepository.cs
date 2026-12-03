using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GameRepository(ApplicationDbContext context) : IGameRepository, IGameQueries
{
    public async Task<IReadOnlyList<Game>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Games
            .AsNoTracking()
            .Include(x => x.GameGenres!)
            .ThenInclude(x => x.Genre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Game>> GetById(GameId id, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .Include(x => x.GameGenres!)
            .ThenInclude(x => x.Genre)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Game>.None;
    }

    public async Task<Option<Game>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity ?? Option<Game>.None;
    }

    public async Task<Game> Add(Game game, CancellationToken cancellationToken)
    {
        await context.Games.AddAsync(game, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return game;
    }
    
    public async Task<Game> Update(Game game, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);

        return game;
    }

    public async Task<Game> Delete(Game game, CancellationToken cancellationToken)
    {
        context.Games.Remove(game);
        await context.SaveChangesAsync(cancellationToken);

        return game;
    }
}