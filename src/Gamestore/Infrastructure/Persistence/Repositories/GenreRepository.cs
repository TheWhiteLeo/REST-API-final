using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Genres;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GenreRepository(GamestoreDbContext context) : IGenreRepository, IGenreQueries
{
    public async Task<Genre> AddAsync(Genre entity, CancellationToken cancellationToken)
    {
        await context.Genres.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Genres
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Genre>> GetByIdAsync(GenreId id, CancellationToken cancellationToken)
    {
        var entity = await context.Genres
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Genre>.None;
    }

    public async Task<Option<Genre>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Genres
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

        return entity ?? Option<Genre>.None;
    }

    public async Task<IReadOnlyList<Genre>> GetByIdsAsync(
        IReadOnlyCollection<GenreId> ids,
        CancellationToken cancellationToken)
    {
        return await context.Genres
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }
}
