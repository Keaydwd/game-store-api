using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using LanguageExt;
using MediatR;

namespace Application.Games.Commands;

public record DeleteGameCommand : IRequest<Either<GameException, Game>>
{
    public required Guid GameId { get; init; }
}

public class DeleteGameCommandHandler(IGameRepository gameRepository)
    : IRequestHandler<DeleteGameCommand, Either<GameException, Game>>
{
    public async Task<Either<GameException, Game>> Handle(
        DeleteGameCommand request,
        CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var game = await gameRepository.GetById(gameId, cancellationToken);

        return await game.MatchAsync(
            g => DeleteEntity(g, cancellationToken),
            () => new GameNotFoundException(gameId));
    }

    private async Task<Either<GameException, Game>> DeleteEntity(Game game, CancellationToken cancellationToken)
    {
        try
        {
            return await gameRepository.Delete(game, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GameUnhandledException(game.Id, exception);
        }
    }
}