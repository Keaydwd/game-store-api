using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Games.Exceptions;
using Domain.Games;
using Domain.Genres;
using LanguageExt;
using MediatR;

namespace Application.Games.Commands;

public record CreateGameCommand : IRequest<Either<GameException, Game>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
    public GameDetails? Details { get; init; }
}

public class CreateGameCommandHandler(
    IGameRepository gameRepository,
    IGenreRepository genreRepository,
    IGameGenreRepository gameGenreRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateGameCommand, Either<GameException, Game>>
{
    public async Task<Either<GameException, Game>> Handle(
        CreateGameCommand request,
        CancellationToken cancellationToken)
    {
        var existingGame = await gameRepository.GetByTitle(request.Title, cancellationToken);

        return await existingGame.MatchAsync(
            g => new GameAlreadyExistsException(g.Id),
            () => CheckGenres(request.GenreIds, cancellationToken)
                .BindAsync(genreIds => CreateEntity(request, genreIds, cancellationToken)));
    }

    private async Task<Either<GameException, List<GenreId>>> CheckGenres(
        IReadOnlyList<Guid> ids,
        CancellationToken cancellationToken)
    {
        var genreIds = ids.Distinct().Select(x => new GenreId(x)).ToList();
        var genres = await genreRepository.GetByIds(genreIds, cancellationToken);
        var missingGenreIds = genreIds.Except(genres.Select(x => x.Id)).ToList();

        return missingGenreIds.Count == 0
            ? Prelude.Right<GameException, List<GenreId>>(genreIds)
            : Prelude.Left<GameException, List<GenreId>>(new GameGenresNotFoundException(GameId.Empty(), missingGenreIds));
    }

    private async Task<Either<GameException, Game>> CreateEntity(
        CreateGameCommand request,
        List<GenreId> genreIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var game = Game.New(
                GameId.New(),
                request.Title,
                request.Description,
                request.Details ?? GameDetails.Empty());

            await gameRepository.Add(game, cancellationToken);
            await gameGenreRepository.AddRange(
                genreIds.Select(genreId => GameGenre.New(game.Id, genreId)).ToList(),
                cancellationToken);

            await notificationService.SendGameCreatedNotification(game, cancellationToken);

            return game;
        }
        catch (Exception exception)
        {
            return new GameUnhandledException(GameId.Empty(), exception);
        }
    }
}