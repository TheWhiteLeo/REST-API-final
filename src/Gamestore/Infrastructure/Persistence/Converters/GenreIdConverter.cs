using Domain.Genres;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public class GenreIdConverter() : ValueConverter<GenreId, Guid>(
    x => x.Value,
    x => new GenreId(x));
