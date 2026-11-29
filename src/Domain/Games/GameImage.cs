namespace Domain.Games;

public class GameImage
{
    public GameImageId Id { get; }
    public string OriginalName { get; }
    public GameId GameId { get; }

    public Game? Game { get; } = null;

    public string FilePath => $"{GameId}/{Id}{Path.GetExtension(OriginalName)}";

    private GameImage(GameImageId id, string originalName, GameId gameId)
    {
        Id = id;
        OriginalName = originalName;
        GameId = gameId;
    }

    public static GameImage New(GameImageId id, string originalName, GameId gameId)
        => new(id, originalName, gameId);
}