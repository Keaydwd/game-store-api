using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using Domain.Genres;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Games.Commands;

public record UpdateGameCommand : IRequest<Either<GameException, Game>>
{
    public required Guid GameId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
    public GameDetails? Details { get; init; }
}

public class UpdateGameCommandHandler(
    IGameRepository gameRepository,
    IGenreRepository genreRepository,
    IGameGenreRepository gameGenreRepository,
    ITransactionManager transactionManager)
    : IRequestHandler<UpdateGameCommand, Either<GameException, Game>>
{
    public async Task<Either<GameException, Game>> Handle(
        UpdateGameCommand request,
        CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);

        await using var transaction = await transactionManager.BeginTransaction(cancellationToken);

        try
        {
            var result = await UpdateGame(gameId, request, cancellationToken);

            if (result.IsRight)
            {
                await transaction.Commit(cancellationToken);
            }
            else
            {
                await transaction.Rollback(cancellationToken);
            }

            return result;
        }
        catch (Exception exception)
        {
            await transaction.Rollback(cancellationToken);
            return new GameUnhandledException(gameId, exception);
        }
    }

    private async Task<Either<GameException, Game>> UpdateGame(
        GameId gameId,
        UpdateGameCommand request,
        CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetById(gameId, cancellationToken);

        return await game.MatchAsync(
            g => CheckDuplicates(g.Id, request.Title, cancellationToken)
                .BindAsync(_ => CheckGenres(g.Id, request.GenreIds, cancellationToken))
                .BindAsync(genreIds => UpdateEntity(g, request, genreIds, cancellationToken)),
            () => new GameNotFoundException(gameId));
    }

    private async Task<Either<GameException, Unit>> CheckDuplicates(
        GameId currentGameId,
        string title,
        CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByTitle(title, cancellationToken);

        return game.Match<Either<GameException, Unit>>(
            g => g.Id == currentGameId ? Unit.Default : new GameAlreadyExistsException(g.Id),
            () => Unit.Default);
    }

    private async Task<Either<GameException, List<GenreId>>> CheckGenres(
        GameId gameId,
        IReadOnlyList<Guid> ids,
        CancellationToken cancellationToken)
    {
        var genreIds = ids.Distinct().Select(x => new GenreId(x)).ToList();
        var genres = await genreRepository.GetByIds(genreIds, cancellationToken);
        var missingGenreIds = genreIds.Except(genres.Select(x => x.Id)).ToList();

        return missingGenreIds.Count == 0
            ? Prelude.Right<GameException, List<GenreId>>(genreIds)
            : Prelude.Left<GameException, List<GenreId>>(new GameGenresNotFoundException(gameId, missingGenreIds));
    }

    private async Task<Either<GameException, Game>> UpdateEntity(
        Game game,
        UpdateGameCommand request,
        List<GenreId> genreIds,
        CancellationToken cancellationToken)
    {
        game.UpdateDetails(request.Title, request.Description, request.Details ?? GameDetails.Empty());

        var currentLinks = game.GameGenres!.ToList();

        var linksToRemove = currentLinks
            .Where(x => !genreIds.Contains(x.GenreId))
            .ToList();

        var linksToAdd = genreIds
            .Where(genreId => currentLinks.All(x => x.GenreId != genreId))
            .Select(genreId => GameGenre.New(game.Id, genreId))
            .ToList();

        await gameGenreRepository.RemoveRange(linksToRemove, cancellationToken);
        await gameGenreRepository.AddRange(linksToAdd, cancellationToken);

        return await gameRepository.Update(game, cancellationToken);
    }
}   