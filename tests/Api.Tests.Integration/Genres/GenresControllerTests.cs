using System.Net;
using System.Net.Http.Json;
using API.Models.Genres;
using Application.Genres.Dtos;
using Domain.Genres;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Genres;
using Xunit;

namespace Api.Tests.Integration.Genres;

public class GenresControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
    private const string BaseRoute = "genres";

    private readonly Genre _existingGenre = GenresTestData.FirstTestGenre();
    private readonly Genre _newGenre = GenresTestData.SecondTestGenre();

    public async Task InitializeAsync()
    {
        await Context.Genres.AddAsync(_existingGenre);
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
    public async Task ShouldCreateGenre()
    {
        // Arrange
        var request = new CreateGenreRequest(_newGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.Name.Should().Be(_newGenre.Name);

        var dbGenre = await Context.Genres.FirstOrDefaultAsync(x => x.Id == new GenreId(responseDto.Id));
        dbGenre.Should().NotBeNull();
        dbGenre!.Name.Should().Be(_newGenre.Name);
        dbGenre.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new CreateGenreRequest(_existingGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbGenres = await Context.Genres
            .Where(x => x.Name == _existingGenre.Name)
            .ToListAsync();

        dbGenres.Should().ContainSingle();
        dbGenres[0].Id.Should().Be(_existingGenre.Id);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateGenreRequest(string.Empty);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey(nameof(CreateGenreRequest.Name));

        var count = await Context.Genres.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseNameExceedsMaxLength()
    {
        // Arrange
        var request = new CreateGenreRequest(new string('A', 256));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey(nameof(CreateGenreRequest.Name));

        var count = await Context.Genres.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldGetGenreById()
    {
        // Arrange
        var route = $"{BaseRoute}/{_existingGenre.Id.Value}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_existingGenre.Id.Value);
        responseDto.Name.Should().Be(_existingGenre.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenGettingUnknownGenre()
    {
        // Arrange
        var route = $"{BaseRoute}/{Guid.NewGuid()}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnBadRequestWhenGettingGenreWithEmptyId()
    {
        // Arrange
        var route = $"{BaseRoute}/{Guid.Empty}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();
    }
}
