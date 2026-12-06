using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Games;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Games;
using Xunit;

namespace Api.Tests.Integration.Games;

public class GameImagesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string FileName = "cover.png";

    private readonly Game _existingGame = GamesTestData.SecondTestGame();

    public GameImagesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldUploadImage()
    {
        // Arrange
        using var content = CreateFileContent();

        // Act
        var response = await Client.PostAsync($"games/{_existingGame.Id}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GameImageDto>();
        responseDto.Should().NotBeNull();

        var imageId = new GameImageId(responseDto!.Id);
        var dbImage = await Context.GameImages.FirstOrDefaultAsync(x => x.Id == imageId);

        dbImage.Should().NotBeNull();
        dbImage!.OriginalName.Should().Be(FileName);
        dbImage.GameId.Should().Be(_existingGame.Id);

        Factory.FileStorage.Files.Should().ContainKey(dbImage.FilePath);
    }

    [Fact]
    public async Task ShouldNotUploadImageBecauseGameNotFound()
    {
        // Arrange
        using var content = CreateFileContent();

        // Act
        var response = await Client.PostAsync($"games/{GameId.New()}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static MultipartFormDataContent CreateFileContent()
    {
        var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");

        var content = new MultipartFormDataContent();
        content.Add(fileContent, "file", FileName);

        return content;
    }

    public async Task InitializeAsync()
    {
        await Context.Games.AddAsync(_existingGame);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Games.RemoveRange(Context.Games);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}   