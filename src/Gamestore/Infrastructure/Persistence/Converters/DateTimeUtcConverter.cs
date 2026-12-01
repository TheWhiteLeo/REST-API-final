using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public class DateTimeUtcConverter() : ValueConverter<DateTime, DateTime>(
    x => x.Kind == DateTimeKind.Utc ? x : x.ToUniversalTime(),
    x => DateTime.SpecifyKind(x, DateTimeKind.Utc));
