using Domain.Games;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IGameRepository
{
    Task<IApplicationTransaction> BeginTransactionAsync(CancellationToken cancellationToken);

    Task<Game> AddAsync(Game entity, CancellationToken cancellationToken);

    Task<Game> UpdateAsync(Game entity, CancellationToken cancellationToken);

    Task<Game> DeleteAsync(Game entity, CancellationToken cancellationToken);

    Task<Option<Game>> GetByIdAsync(GameId id, CancellationToken cancellationToken);

    Task<Option<Game>> GetByTitleAsync(string title, CancellationToken cancellationToken);
}
