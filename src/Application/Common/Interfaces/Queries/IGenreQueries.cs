using Domain.Genres;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IGenreQueries
{
    Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken cancellationToken);

    Task<Option<Genre>> GetByIdAsync(GenreId id, CancellationToken cancellationToken);
}
