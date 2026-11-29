using Domain.Games;

namespace Application.Common.Interfaces.Repositories;

public interface IGameGenreRepository
{
    Task<IReadOnlyList<GameGenre>> GetByGameIdAsync(GameId gameId, CancellationToken cancellationToken);

    Task AddRangeAsync(IReadOnlyCollection<GameGenre> entities, CancellationToken cancellationToken);

    Task RemoveRangeAsync(IReadOnlyCollection<GameGenre> entities, CancellationToken cancellationToken);
}
