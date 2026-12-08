using Domain.Genres;

namespace Application.Genres.Exceptions;

public class UnhandledGenreException(GenreId genreId, Exception innerException)
    : GenreException(genreId, "Unexpected error occurred while processing genre.", innerException);
