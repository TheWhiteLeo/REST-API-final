using Domain.Games;

namespace Application.Common.Interfaces.Repositories;

public interface IGameImageRepository
{
    Task<GameImage> AddAsync(GameImage entity, CancellationToken cancellationToken);
}
