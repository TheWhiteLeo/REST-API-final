using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.Games.Dtos;
using Domain.Games;
using Domain.Genres;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Games;
using Tests.Data.Genres;
using Xunit;

namespace Api.Tests.Integration.Games;

public class GameImagesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "games";

    private readonly Genre _genre;
    private readonly Game _existingGame;

    public GameImagesControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
        _genre = GenresTestData.FirstTestGenre();
        _existingGame = GamesTestData.FirstTestGame(_genre.Id);
    }

    public async Task InitializeAsync()
    {
        await Context.Genres.AddAsync(_genre);
        await Context.Games.AddAsync(_existingGame);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.GameImages.RemoveRange(Context.GameImages);
        Context.GameGenres.RemoveRange(Context.GameGenres);
        Context.Games.RemoveRange(Context.Games);
        Context.Genres.RemoveRange(Context.Genres);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        DisposeScope();
    }

    [Fact]
    public async Task ShouldUploadImageToExistingGame()
    {
        // Arrange
        var route = $"{BaseRoute}/{_existingGame.Id.Value}/images";
        using var form = CreateMultipartContent("box-art.png", GameImagesTestData.SampleImageBytes());

        // Act
        var response = await Client.PostAsync(route, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<GameImageDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.GameId.Should().Be(_existingGame.Id.Value);
        responseDto.OriginalName.Should().Be("box-art.png");
        responseDto.FilePath.Should().Be($"{_existingGame.Id.Value}/{responseDto.Id}.png");

        var dbImage = await Context.GameImages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new GameImageId(responseDto.Id));

        dbImage.Should().NotBeNull();
        dbImage!.OriginalName.Should().Be("box-art.png");
        dbImage.GameId.Should().Be(_existingGame.Id);
    }

    [Fact]
    public async Task ShouldNotUploadImageToUnknownGame()
    {
        // Arrange
        var route = $"{BaseRoute}/{Guid.NewGuid()}/images";
        using var form = CreateMultipartContent("cover.jpg", GameImagesTestData.SampleImageBytes());

        // Act
        var response = await Client.PostAsync(route, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var count = await Context.GameImages.CountAsync();
        count.Should().Be(0);
    }

    [Fact]
    public async Task ShouldNotUploadEmptyFile()
    {
        // Arrange
        var route = $"{BaseRoute}/{_existingGame.Id.Value}/images";
        using var form = CreateMultipartContent("empty.png", []);

        // Act
        var response = await Client.PostAsync(route, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ShouldNotUploadImageWithEmptyGameId()
    {
        // Arrange
        var route = $"{BaseRoute}/{Guid.Empty}/images";
        using var form = CreateMultipartContent("cover.png", GameImagesTestData.SampleImageBytes());

        // Act
        var response = await Client.PostAsync(route, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();
    }

    private static MultipartFormDataContent CreateMultipartContent(string fileName, byte[] bytes)
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", fileName);

        return content;
    }
}
