using Domain.Genres;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IGenreRepository
{
    Task<Genre> AddAsync(Genre entity, CancellationToken cancellationToken);

    Task<Option<Genre>> GetByIdAsync(GenreId id, CancellationToken cancellationToken);

    Task<Option<Genre>> GetByNameAsync(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<Genre>> GetByIdsAsync(IReadOnlyCollection<GenreId> ids, CancellationToken cancellationToken);
}
