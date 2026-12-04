using Domain.Games;

namespace Api.Dtos;

public record GameDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    GameDetailsDto Details,
    List<GenreDto> Genres)
{
    public static GameDto FromDomainModel(Game game)
        => new(
            Id: game.Id.Value,
            Title: game.Title,
            Description: game.Description,
            CreatedAt: game.CreatedAt,
            UpdatedAt: game.UpdatedAt,
            Details: GameDetailsDto.FromDomainModel(game.Details),
            Genres: game.GameGenres!
                .Where(x => x.Genre is not null)
                .Select(x => GenreDto.FromDomainModel(x.Genre!))
                .ToList());
}

public record GameDetailsDto(string? Developer, int? ReleaseYear, decimal? Price)
{
    public static GameDetailsDto FromDomainModel(GameDetails details)
        => new(details.Developer, details.ReleaseYear, details.Price);

    public GameDetails ToDomainModel()
        => GameDetails.New(Developer, ReleaseYear, Price);
}

public record CreateGameDto(
    string Title,
    string Description,
    List<Guid> GenreIds,
    GameDetailsDto? Details);

public record UpdateGameDto(
    Guid Id,
    string Title,
    string Description,
    List<Guid> GenreIds,
    GameDetailsDto? Details);
    
public record GameImageDto(Guid Id, Guid GameId, string OriginalName, string FilePath)
{
    public static GameImageDto FromDomainModel(GameImage image)
        => new(image.Id.Value, image.GameId.Value, image.OriginalName, image.FilePath);
}