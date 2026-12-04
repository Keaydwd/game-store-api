using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Games.Exceptions;
using Domain.Games;
using LanguageExt;
using MediatR;

namespace Application.Games.Commands;

public record UploadGameImageCommand : IRequest<Either<GameException, GameImage>>
{
    public required Guid GameId { get; init; }
    public required string OriginalName { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadGameImageCommandHandler(
    IGameRepository gameRepository,
    IGameImageRepository gameImageRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadGameImageCommand, Either<GameException, GameImage>>
{
    public async Task<Either<GameException, GameImage>> Handle(
        UploadGameImageCommand request,
        CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var game = await gameRepository.GetById(gameId, cancellationToken);

        return await game.MatchAsync(
            g => CreateImage(g.Id, request, cancellationToken),
            () => new GameNotFoundException(gameId));
    }

    private async Task<Either<GameException, GameImage>> CreateImage(
        GameId gameId,
        UploadGameImageCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var image = GameImage.New(GameImageId.New(), request.OriginalName, gameId);

            await gameImageRepository.Add(image, cancellationToken);
            await fileStorage.Save(image.FilePath, request.FileStream, cancellationToken);

            return image;
        }
        catch (Exception exception)
        {
            return new GameUnhandledException(gameId, exception);
        }
    }
}