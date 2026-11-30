using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using Domain.Genres;
using LanguageExt;
using MediatR;

namespace Application.Games.Commands;

public record CreateGameCommand : IRequest<Either<GameException, Game>>
{
    public required string Title { get; init; }

    public required string Description { get; init; }

    public required IReadOnlyList<Guid> GenreIds { get; init; }

    public GameAttributes? Attributes { get; init; }
}

public class CreateGameCommandHandler(
    IGameRepository gameRepository,
    IGameQueries gameQueries,
    IGenreRepository genreRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreateGameCommand, Either<GameException, Game>>
{
    public async Task<Either<GameException, Game>> Handle(
        CreateGameCommand request,
        CancellationToken cancellationToken)
    {
        var existingGame = await gameRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await existingGame.MatchAsync(
            g => new GameAlreadyExistsException(g.Id),
            () => CheckGenresAndCreateAsync(request, cancellationToken));
    }

    private async Task<Either<GameException, Game>> CheckGenresAndCreateAsync(
        CreateGameCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var requestedGenreIds = request.GenreIds
                .Distinct()
                .Select(id => new GenreId(id))
                .ToList();

            var foundGenres = await genreRepository.GetByIdsAsync(requestedGenreIds, cancellationToken);
            var foundGenreIds = foundGenres.Select(g => g.Id).ToHashSet();
            var missingGenreIds = requestedGenreIds
                .Where(id => !foundGenreIds.Contains(id))
                .ToList();

            if (missingGenreIds.Count != 0)
            {
                return new GameGenresNotFoundException(GameId.Empty(), missingGenreIds);
            }

            var gameId = GameId.New();
            var gameGenres = requestedGenreIds
                .Select(genreId => GameGenre.New(gameId, genreId))
                .ToList();

            var entity = Game.New(
                gameId,
                request.Title,
                request.Description,
                request.Attributes,
                gameGenres);

            var created = await gameRepository.AddAsync(entity, cancellationToken);

            await emailSendingService.SendEmailAsync(
                "catalog@gamestore.local",
                $"New game added: {created.Title}",
                $"Game '{created.Title}' ({created.Id}) has been added to the catalog.",
                cancellationToken);

            var loaded = await gameQueries.GetByIdAsync(created.Id, cancellationToken);

            return loaded.Match<Either<GameException, Game>>(
                g => g,
                () => created);
        }
        catch (Exception exception)
        {
            return new UnhandledGameException(GameId.Empty(), exception);
        }
    }
}
