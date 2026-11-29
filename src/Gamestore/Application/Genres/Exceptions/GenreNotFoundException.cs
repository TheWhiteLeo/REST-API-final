using Domain.Genres;

namespace Application.Genres.Exceptions;

public class GenreNotFoundException(GenreId genreId)
    : GenreException(genreId, $"Genre under id {genreId} was not found.");
