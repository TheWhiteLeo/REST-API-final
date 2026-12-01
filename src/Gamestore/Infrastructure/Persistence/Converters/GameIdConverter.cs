using Domain.Games;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public class GameIdConverter() : ValueConverter<GameId, Guid>(
    x => x.Value,
    x => new GameId(x));
