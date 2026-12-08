using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GameRepository(GamestoreDbContext context) : IGameRepository, IGameQueries
{
    public async Task<IApplicationTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        return new EfCoreApplicationTransaction(transaction);
    }

    public async Task<Game> AddAsync(Game entity, CancellationToken cancellationToken)
    {
        await context.Games.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<Game> UpdateAsync(Game entity, CancellationToken cancellationToken)
    {
        context.Games.Update(entity);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<Game> DeleteAsync(Game entity, CancellationToken cancellationToken)
    {
        context.Games.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Games
            .AsNoTracking()
            .Include(x => x.Genres!)
            .ThenInclude(x => x.Genre)
            .Include(x => x.Images)
            .ToListAsync(cancellationToken);
    }

    async Task<Option<Game>> IGameQueries.GetByIdAsync(GameId id, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .AsNoTracking()
            .Include(x => x.Genres!)
            .ThenInclude(x => x.Genre)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Game>.None;
    }

    async Task<Option<Game>> IGameRepository.GetByIdAsync(GameId id, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Game>.None;
    }

    public async Task<Option<Game>> GetByTitleAsync(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity ?? Option<Game>.None;
    }
}
