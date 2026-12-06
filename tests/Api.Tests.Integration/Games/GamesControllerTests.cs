using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Games;
using Domain.Genres;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Games;
using Tests.Data.Genres;
using Xunit;

namespace Api.Tests.Integration.Games;

public class GamesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string GamesRoute = "games";

    private readonly Genre _firstGenre = GenresTestData.FirstTestGenre();
    private readonly Genre _secondGenre = GenresTestData.SecondTestGenre();
    private readonly Genre _thirdGenre = GenresTestData.ThirdTestGenre();

    private readonly Game _existingGame = GamesTestData.SecondTestGame();
    private readonly Game _newGame = GamesTestData.FirstTestGame();
    private readonly GameImage _existingImage;

    public GamesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _existingImage = GamesTestData.TestGameImage(_existingGame.Id);
    }

    [Fact]
    public async Task ShouldGetAllGamesWithGenres()
    {
        // Act
        var response = await Client.GetAsync(GamesRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var games = await response.Content.ReadFromJsonAsync<List<GameDto>>();
        games.Should().NotBeNull();
        games!.Should().ContainSingle();

        var game = games.Single();
        game.Id.Should().Be(_existingGame.Id.Value);
        game.Genres.Select(x => x.Id).Should().BeEquivalentTo(new[] { _firstGenre.Id.Value, _secondGenre.Id.Value });
    }

    [Fact]
    public async Task ShouldCreateGame()
    {
        // Arrange
        var request = new CreateGameDto(
            _newGame.Title,
            _newGame.Description,
            [_firstGenre.Id.Value, _thirdGenre.Id.Value],
            GameDetailsDto.FromDomainModel(_newGame.Details));

        // Act
        var response = await Client.PostAsJsonAsync(GamesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GameDto>();
        responseDto.Should().NotBeNull();

        var gameId = new GameId(responseDto!.Id);
        var dbGame = await Context.Games
            .Include(x => x.GameGenres!)
            .FirstOrDefaultAsync(x => x.Id == gameId);

        dbGame.Should().NotBeNull();
        dbGame!.Title.Should().Be(_newGame.Title);
        dbGame.Description.Should().Be(_newGame.Description);
        dbGame.Details.Developer.Should().Be(_newGame.Details.Developer);
        dbGame.Details.ReleaseYear.Should().Be(_newGame.Details.ReleaseYear);
        dbGame.Details.Price.Should().Be(_newGame.Details.Price);
        dbGame.GameGenres!.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _firstGenre.Id, _thirdGenre.Id });

        Factory.NotificationService.NotifiedGames.Should().Contain(x => x.Id == gameId);
    }

    [Fact]
    public async Task ShouldNotCreateGameBecauseGenreNotFound()
    {
        // Arrange
        var unknownGenreId = Guid.NewGuid();
        var request = new CreateGameDto(
            _newGame.Title,
            _newGame.Description,
            [_firstGenre.Id.Value, unknownGenreId],
            null);

        // Act
        var response = await Client.PostAsJsonAsync(GamesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain(unknownGenreId.ToString());

        var gameExists = await Context.Games.AnyAsync(x => x.Title == _newGame.Title);
        gameExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotCreateGameBecauseTitleAlreadyExists()
    {
        // Arrange
        var request = new CreateGameDto(
            _existingGame.Title,
            _newGame.Description,
            [_firstGenre.Id.Value],
            null);

        // Act
        var response = await Client.PostAsJsonAsync(GamesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("ab", "Valid description", true)]
    [InlineData("Valid title", "ab", true)]
    [InlineData("Valid title", "Valid description", false)]
    public async Task ShouldNotCreateGameBecauseRequestIsInvalid(string title, string description, bool withGenres)
    {
        // Arrange
        var genreIds = withGenres ? new List<Guid> { _firstGenre.Id.Value } : new List<Guid>();
        var request = new CreateGameDto(title, description, genreIds, null);

        // Act
        var response = await Client.PostAsJsonAsync(GamesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateGame()
    {
        // Arrange
        var request = new UpdateGameDto(
            _existingGame.Id.Value,
            _newGame.Title,
            _newGame.Description,
            [_secondGenre.Id.Value, _thirdGenre.Id.Value],
            GameDetailsDto.FromDomainModel(_newGame.Details));

        // Act
        var response = await Client.PutAsJsonAsync(GamesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbGame = await Context.Games
            .Include(x => x.GameGenres!)
            .FirstOrDefaultAsync(x => x.Id == _existingGame.Id);

        dbGame.Should().NotBeNull();
        dbGame!.Title.Should().Be(_newGame.Title);
        dbGame.Description.Should().Be(_newGame.Description);
        dbGame.UpdatedAt.Should().NotBeNull();
        dbGame.Details.Developer.Should().Be(_newGame.Details.Developer);

        // перший жанр прибрано, другий залишився, третій додано
        dbGame.GameGenres!.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _secondGenre.Id, _thirdGenre.Id });
    }

    [Fact]
    public async Task ShouldNotUpdateGameBecauseGenreNotFound()
    {
        // Arrange
        var request = new UpdateGameDto(
            _existingGame.Id.Value,
            _newGame.Title,
            _newGame.Description,
            [Guid.NewGuid()],
            null);

        // Act
        var response = await Client.PutAsJsonAsync(GamesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbGame = await Context.Games.FirstAsync(x => x.Id == _existingGame.Id);
        dbGame.Title.Should().Be(_existingGame.Title);
    }

    [Fact]
    public async Task ShouldNotUpdateGameBecauseGameNotFound()
    {
        // Arrange
        var request = new UpdateGameDto(
            Guid.NewGuid(),
            _newGame.Title,
            _newGame.Description,
            [_firstGenre.Id.Value],
            null);

        // Act
        var response = await Client.PutAsJsonAsync(GamesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteGame()
    {
        // Act
        var response = await Client.DeleteAsync($"{GamesRoute}/{_existingGame.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.Games.AnyAsync(x => x.Id == _existingGame.Id)).Should().BeFalse();
        (await Context.GameGenres.AnyAsync(x => x.GameId == _existingGame.Id)).Should().BeFalse();
        (await Context.GameImages.AnyAsync(x => x.GameId == _existingGame.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotDeleteGameBecauseGameNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{GamesRoute}/{GameId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Genres.AddRangeAsync(_firstGenre, _secondGenre, _thirdGenre);
        await Context.Games.AddAsync(_existingGame);
        await Context.GameGenres.AddRangeAsync(
            GameGenre.New(_existingGame.Id, _firstGenre.Id),
            GameGenre.New(_existingGame.Id, _secondGenre.Id));
        await Context.GameImages.AddAsync(_existingImage);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Games.RemoveRange(Context.Games);
        await Context.SaveChangesAsync();

        Context.Genres.RemoveRange(Context.Genres);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }
}