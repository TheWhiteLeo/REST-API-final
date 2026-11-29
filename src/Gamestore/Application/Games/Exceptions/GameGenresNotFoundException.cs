using Domain.Games;
using Domain.Genres;

namespace Application.Games.Exceptions;

public class GameGenresNotFoundException(GameId gameId, IReadOnlyCollection<GenreId> missingGenreIds)
    : GameException(
        gameId,
        $"Genres not found: {string.Join(", ", missingGenreIds.Select(id => id.Value))}.")
{
    public IReadOnlyCollection<GenreId> MissingGenreIds { get; } = missingGenreIds;
}
