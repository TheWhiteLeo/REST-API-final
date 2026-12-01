using Domain.Games;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public class GameImageIdConverter() : ValueConverter<GameImageId, Guid>(
    x => x.Value,
    x => new GameImageId(x));
