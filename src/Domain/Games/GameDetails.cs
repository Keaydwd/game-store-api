namespace Domain.Games;

public class GameDetails
{
    public string? Developer { get; private set; }
    public int? ReleaseYear { get; private set; }
    public decimal? Price { get; private set; }

    private GameDetails(string? developer, int? releaseYear, decimal? price)
    {
        Developer = developer;
        ReleaseYear = releaseYear;
        Price = price;
    }

    public static GameDetails New(string? developer, int? releaseYear, decimal? price)
        => new(developer, releaseYear, price);

    public static GameDetails Empty()
        => new(null, null, null);
}