using Domain.Games;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IGameQueries
{
    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken);

    Task<Option<Game>> GetByIdAsync(GameId id, CancellationToken cancellationToken);
}
