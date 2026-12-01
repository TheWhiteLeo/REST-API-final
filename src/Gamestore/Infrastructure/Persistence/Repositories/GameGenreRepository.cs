using Application.Common.Interfaces.Repositories;
using Domain.Games;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GameGenreRepository(GamestoreDbContext context) : IGameGenreRepository
{
    public async Task<IReadOnlyList<GameGenre>> GetByGameIdAsync(
        GameId gameId,
        CancellationToken cancellationToken)
    {
        return await context.GameGenres
            .Where(x => x.GameId == gameId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<GameGenre> entities,
        CancellationToken cancellationToken)
    {
        await context.GameGenres.AddRangeAsync(entities, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRangeAsync(
        IReadOnlyCollection<GameGenre> entities,
        CancellationToken cancellationToken)
    {
        context.GameGenres.RemoveRange(entities);
        await context.SaveChangesAsync(cancellationToken);
    }
}
