using Domain.Genres;

namespace Application.Genres.Exceptions;

public abstract class GenreException(GenreId genreId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public GenreId GenreId { get; } = genreId;
}
