using Application.Common.Interfaces.Repositories;
using Domain.Games;

namespace Infrastructure.Persistence.Repositories;

public class GameImageRepository(GamestoreDbContext context) : IGameImageRepository
{
    public async Task<GameImage> AddAsync(GameImage entity, CancellationToken cancellationToken)
    {
        await context.GameImages.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }
}
