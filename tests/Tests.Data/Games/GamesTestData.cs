using Domain.Games;

namespace Tests.Data.Games;

public static class GamesTestData
{
    public static Game FirstTestGame() => Game.New(
        GameId.New(),
        "First test game",
        "First test game description",
        GameDetails.New("Test Studio", 2020, 19.99m));

    public static Game SecondTestGame() => Game.New(
        GameId.New(),
        "Second test game",
        "Second test game description",
        GameDetails.Empty());

    public static GameImage TestGameImage(GameId gameId) => GameImage.New(
        GameImageId.New(),
        "cover.png",
        gameId);
}