using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class GamestoreDbContextInitialiser(GamestoreDbContext dbContext)
{
    public async Task InitialiseAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
