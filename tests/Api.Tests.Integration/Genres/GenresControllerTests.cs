using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Genres;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Genres;
using Xunit;

namespace Api.Tests.Integration.Genres;

public class GenresControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string GenresRoute = "genres";

    private readonly Genre _existingGenre = GenresTestData.FirstTestGenre();
    private readonly Genre _newGenre = GenresTestData.SecondTestGenre();

    public GenresControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldCreateGenre()
    {
        // Arrange
        var request = new CreateGenreDto(_newGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(GenresRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        responseDto.Should().NotBeNull();

        var genreId = new GenreId(responseDto!.Id);
        var dbGenre = await Context.Genres.FirstOrDefaultAsync(x => x.Id == genreId);

        dbGenre.Should().NotBeNull();
        dbGenre!.Name.Should().Be(_newGenre.Name);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new CreateGenreDto(_existingGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(GenresRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var genresWithSameName = await Context.Genres.CountAsync(x => x.Name == _existingGenre.Name);
        genresWithSameName.Should().Be(1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(256)]
    public async Task ShouldNotCreateGenreBecauseNameIsInvalid(int nameLength)
    {
        // Arrange
        var request = new CreateGenreDto(new string('a', nameLength));

        // Act
        var response = await Client.PostAsJsonAsync(GenresRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldGetGenreById()
    {
        // Act
        var response = await Client.GetAsync($"{GenresRoute}/{_existingGenre.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_existingGenre.Id.Value);
        responseDto.Name.Should().Be(_existingGenre.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundForUnknownGenre()
    {
        // Act
        var response = await Client.GetAsync($"{GenresRoute}/{GenreId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Genres.AddAsync(_existingGenre);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Genres.RemoveRange(Context.Genres);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}