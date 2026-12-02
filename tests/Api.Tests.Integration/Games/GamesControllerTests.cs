using System.Net;
using System.Net.Http.Json;
using API.Models.Games;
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

public class GamesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "games";

    private readonly Genre _firstGenre;
    private readonly Genre _secondGenre;
    private readonly Genre _thirdGenre;
    private readonly Game _existingGame;
    private readonly Game _secondExistingGame;
    private readonly Game _newGame;
    private readonly Game _updatedGameData;
    private readonly GameImage _existingGameImage;

    public GamesControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
        _firstGenre = GenresTestData.FirstTestGenre();
        _secondGenre = GenresTestData.SecondTestGenre();
        _thirdGenre = GenresTestData.ThirdTestGenre();

        _existingGame = GamesTestData.FirstTestGame(_firstGenre.Id, _secondGenre.Id);
        _secondExistingGame = GamesTestData.SecondTestGame(_firstGenre.Id);
        _newGame = GamesTestData.ThirdTestGame(_secondGenre.Id, _thirdGenre.Id);
        _updatedGameData = GamesTestData.FourthTestGame(_thirdGenre.Id);
        _existingGameImage = GameImagesTestData.FirstTestImage(_existingGame.Id);
    }

    public async Task InitializeAsync()
    {
        await Context.Genres.AddRangeAsync(_firstGenre, _secondGenre, _thirdGenre);
        await Context.Games.AddRangeAsync(_existingGame, _secondExistingGame);
        await Context.GameImages.AddAsync(_existingGameImage);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        EmailService.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.GameImages.RemoveRange(Context.GameImages);
        Context.GameGenres.RemoveRange(Context.GameGenres);
        Context.Games.RemoveRange(Context.Games);
        Context.Genres.RemoveRange(Context.Genres);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        EmailService.Clear();
        DisposeScope();
    }

    [Fact]
    public async Task ShouldListGamesWithAssignedGenres()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var games = await response.Content.ReadFromJsonAsync<List<GameDto>>();
        games.Should().NotBeNull();
        games!.Should().HaveCount(2);

        var first = games.Single(g => g.Id == _existingGame.Id.Value);
        first.Title.Should().Be(_existingGame.Title);
        first.Genres.Select(g => g.Id).Should().BeEquivalentTo([_firstGenre.Id.Value, _secondGenre.Id.Value]);

        var second = games.Single(g => g.Id == _secondExistingGame.Id.Value);
        second.Title.Should().Be(_secondExistingGame.Title);
        second.Genres.Select(g => g.Id).Should().BeEquivalentTo([_firstGenre.Id.Value]);
    }

    [Fact]
    public async Task ShouldCreateGameWithGenresAndAttributes()
    {
        // Arrange
        var request = new CreateGameRequest(
            _newGame.Title,
            _newGame.Description,
            [_secondGenre.Id.Value, _thirdGenre.Id.Value],
            ToAttributesModel(_newGame.Attributes));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<GameDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.Title.Should().Be(_newGame.Title);
        responseDto.Description.Should().Be(_newGame.Description);
        responseDto.Attributes.Should().Be(GameAttributesDto.FromDomainModel(_newGame.Attributes));
        responseDto.Genres.Select(g => g.Id).Should().BeEquivalentTo([_secondGenre.Id.Value, _thirdGenre.Id.Value]);

        var dbGame = await Context.Games
            .AsNoTracking()
            .Include(g => g.Genres)
            .FirstOrDefaultAsync(g => g.Id == new GameId(responseDto.Id));

        dbGame.Should().NotBeNull();
        dbGame!.Title.Should().Be(_newGame.Title);
        dbGame.Description.Should().Be(_newGame.Description);
        dbGame.Attributes.Should().Be(_newGame.Attributes);
        dbGame.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_secondGenre.Id, _thirdGenre.Id]);

        EmailService.Messages.Should().ContainSingle(m => m.Subject.Contains(_newGame.Title));
    }

    [Fact]
    public async Task ShouldNotCreateGameBecauseGenreNotFound()
    {
        // Arrange
        var missingGenreId = Guid.NewGuid();
        var request = new CreateGameRequest(
            _newGame.Title,
            _newGame.Description,
            [_firstGenre.Id.Value, missingGenreId],
            ToAttributesModel(_newGame.Attributes));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missingGenreId.ToString());

        var exists = await Context.Games.AnyAsync(g => g.Title == _newGame.Title);
        exists.Should().BeFalse();
        EmailService.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotCreateGameBecauseTitleAlreadyExists()
    {
        // Arrange
        var request = new CreateGameRequest(
            _existingGame.Title,
            _newGame.Description,
            [_firstGenre.Id.Value]);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var count = await Context.Games.CountAsync(g => g.Title == _existingGame.Title);
        count.Should().Be(1);
        EmailService.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotCreateGameBecauseRequestIsInvalid()
    {
        // Arrange (passes DataAnnotations [Required], caught by MediatR FluentValidation pipeline)
        var request = new CreateGameRequest(
            "ab",
            "xy",
            [Guid.Empty]);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey(nameof(CreateGameRequest.Title));
        problem.Errors.Should().ContainKey(nameof(CreateGameRequest.Description));

        var totalGames = await Context.Games.CountAsync();
        totalGames.Should().Be(2);
    }

    [Fact]
    public async Task ShouldUpdateGameAndResyncGenres()
    {
        // Arrange
        var request = new UpdateGameRequest(
            _existingGame.Id.Value,
            _updatedGameData.Title,
            _updatedGameData.Description,
            [_secondGenre.Id.Value, _thirdGenre.Id.Value],
            ToAttributesModel(_updatedGameData.Attributes));

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GameDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_existingGame.Id.Value);
        responseDto.Title.Should().Be(_updatedGameData.Title);
        responseDto.Description.Should().Be(_updatedGameData.Description);
        responseDto.UpdatedAt.Should().NotBeNull();
        responseDto.Attributes.Should().Be(GameAttributesDto.FromDomainModel(_updatedGameData.Attributes));
        responseDto.Genres.Select(g => g.Id).Should().BeEquivalentTo([_secondGenre.Id.Value, _thirdGenre.Id.Value]);

        var dbGame = await Context.Games
            .AsNoTracking()
            .Include(g => g.Genres)
            .SingleAsync(g => g.Id == _existingGame.Id);

        dbGame.Title.Should().Be(_updatedGameData.Title);
        dbGame.Description.Should().Be(_updatedGameData.Description);
        dbGame.UpdatedAt.Should().NotBeNull();
        dbGame.Attributes.Should().Be(_updatedGameData.Attributes);
        dbGame.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_secondGenre.Id, _thirdGenre.Id]);
        dbGame.Genres!.Select(x => x.GenreId).Should().NotContain(_firstGenre.Id);
    }

    [Fact]
    public async Task ShouldUpdateGameWithoutChangingTitle()
    {
        // Arrange
        var request = new UpdateGameRequest(
            _existingGame.Id.Value,
            _existingGame.Title,
            _updatedGameData.Description,
            [_thirdGenre.Id.Value],
            ToAttributesModel(_updatedGameData.Attributes));

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbGame = await Context.Games
            .AsNoTracking()
            .Include(g => g.Genres)
            .SingleAsync(g => g.Id == _existingGame.Id);

        dbGame.Title.Should().Be(_existingGame.Title);
        dbGame.Description.Should().Be(_updatedGameData.Description);
        dbGame.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_thirdGenre.Id]);
    }

    [Fact]
    public async Task ShouldNotUpdateGameBecauseTitleTakenByAnotherGame()
    {
        // Arrange
        var request = new UpdateGameRequest(
            _existingGame.Id.Value,
            _secondExistingGame.Title,
            _updatedGameData.Description,
            [_thirdGenre.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbGame = await Context.Games
            .AsNoTracking()
            .Include(g => g.Genres)
            .SingleAsync(g => g.Id == _existingGame.Id);

        dbGame.Title.Should().Be(_existingGame.Title);
        dbGame.Description.Should().Be(_existingGame.Description);
        dbGame.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_firstGenre.Id, _secondGenre.Id]);
    }

    [Fact]
    public async Task ShouldNotUpdateGameBecauseGenreNotFound()
    {
        // Arrange
        var missingGenreId = Guid.NewGuid();
        var request = new UpdateGameRequest(
            _existingGame.Id.Value,
            _updatedGameData.Title,
            _updatedGameData.Description,
            [_thirdGenre.Id.Value, missingGenreId]);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missingGenreId.ToString());

        var dbGame = await Context.Games
            .AsNoTracking()
            .Include(g => g.Genres)
            .SingleAsync(g => g.Id == _existingGame.Id);

        dbGame.Title.Should().Be(_existingGame.Title);
        dbGame.Description.Should().Be(_existingGame.Description);
        dbGame.Genres!.Select(x => x.GenreId).Should().BeEquivalentTo([_firstGenre.Id, _secondGenre.Id]);
    }

    [Fact]
    public async Task ShouldNotUpdateGameBecauseGameNotFound()
    {
        // Arrange
        var request = new UpdateGameRequest(
            Guid.NewGuid(),
            _updatedGameData.Title,
            _updatedGameData.Description,
            [_firstGenre.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotUpdateGameBecauseRequestIsInvalid()
    {
        // Arrange (Guid.Empty caught by MediatR FluentValidation pipeline)
        var request = new UpdateGameRequest(
            Guid.Empty,
            _updatedGameData.Title,
            _updatedGameData.Description,
            [_firstGenre.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey(nameof(UpdateGameRequest.Id));
    }

    [Fact]
    public async Task ShouldDeleteGameAndCascadeRemoveLinksAndAttachments()
    {
        // Arrange
        var route = $"{BaseRoute}/{_existingGame.Id.Value}";

        // Act
        var response = await Client.DeleteAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var gameExists = await Context.Games.AnyAsync(g => g.Id == _existingGame.Id);
        var linksExist = await Context.GameGenres.AnyAsync(gg => gg.GameId == _existingGame.Id);
        var imagesExist = await Context.GameImages.AnyAsync(img => img.GameId == _existingGame.Id);
        var genresCount = await Context.Genres.CountAsync();

        gameExists.Should().BeFalse();
        linksExist.Should().BeFalse();
        imagesExist.Should().BeFalse();
        genresCount.Should().Be(3);
    }

    [Fact]
    public async Task ShouldNotDeleteGameBecauseGameNotFound()
    {
        // Arrange
        var route = $"{BaseRoute}/{Guid.NewGuid()}";

        // Act
        var response = await Client.DeleteAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var totalGames = await Context.Games.CountAsync();
        totalGames.Should().Be(2);
    }

    private static GameAttributesModel ToAttributesModel(GameAttributes attributes)
        => new(
            attributes.ReleaseYear,
            attributes.Developer,
            attributes.Publisher,
            attributes.AgeRating);
}
