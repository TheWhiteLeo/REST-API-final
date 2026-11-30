using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using Domain.Genres;
using LanguageExt;
using MediatR;

namespace Application.Games.Commands;

public record UpdateGameCommand : IRequest<Either<GameException, Game>>
{
    public required Guid Id { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    public required IReadOnlyList<Guid> GenreIds { get; init; }

    public GameAttributes? Attributes { get; init; }
}

public class UpdateGameCommandHandler(
    IGameRepository gameRepository,
    IGameQueries gameQueries,
    IGenreRepository genreRepository,
    IGameGenreRepository gameGenreRepository)
    : IRequestHandler<UpdateGameCommand, Either<GameException, Game>>
{
    public async Task<Either<GameException, Game>> Handle(
        UpdateGameCommand request,
        CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.Id);

        await using var transaction = await gameRepository.BeginTransactionAsync(cancellationToken);

        try
        {
            var existingGame = await gameRepository.GetByIdAsync(gameId, cancellationToken);

            var result = await existingGame.MatchAsync(
                game => CheckTitleAndUpdateAsync(game, request, cancellationToken),
                () => Task.FromResult<Either<GameException, Game>>(new GameNotFoundException(gameId)));

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new UnhandledGameException(gameId, exception);
        }
    }

    private async Task<Either<GameException, Game>> CheckTitleAndUpdateAsync(
        Game game,
        UpdateGameCommand request,
        CancellationToken cancellationToken)
    {
        var gameWithSameTitle = await gameRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await gameWithSameTitle.MatchAsync(
            other => other.Id != game.Id
                ? Task.FromResult<Either<GameException, Game>>(new GameAlreadyExistsException(other.Id))
                : CheckGenresAndSyncAsync(game, request, cancellationToken),
            () => CheckGenresAndSyncAsync(game, request, cancellationToken));
    }

    private async Task<Either<GameException, Game>> CheckGenresAndSyncAsync(
        Game game,
        UpdateGameCommand request,
        CancellationToken cancellationToken)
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
            return new GameGenresNotFoundException(game.Id, missingGenreIds);
        }

        game.UpdateDetails(request.Title, request.Description, request.Attributes);
        await gameRepository.UpdateAsync(game, cancellationToken);

        var currentLinks = await gameGenreRepository.GetByGameIdAsync(game.Id, cancellationToken);
        var requestedSet = requestedGenreIds.ToHashSet();
        var currentSet = currentLinks.Select(x => x.GenreId).ToHashSet();

        var toRemove = currentLinks
            .Where(x => !requestedSet.Contains(x.GenreId))
            .ToList();

        var toAdd = requestedGenreIds
            .Where(id => !currentSet.Contains(id))
            .Select(id => GameGenre.New(game.Id, id))
            .ToList();

        if (toRemove.Count != 0)
        {
            await gameGenreRepository.RemoveRangeAsync(toRemove, cancellationToken);
        }

        if (toAdd.Count != 0)
        {
            await gameGenreRepository.AddRangeAsync(toAdd, cancellationToken);
        }

        var refreshed = await gameQueries.GetByIdAsync(game.Id, cancellationToken);

        return refreshed.Match<Either<GameException, Game>>(
            g => g,
            () => game);
    }
}
