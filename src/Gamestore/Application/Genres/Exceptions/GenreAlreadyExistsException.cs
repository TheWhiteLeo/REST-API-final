using Domain.Genres;

namespace Application.Genres.Exceptions;

public class GenreAlreadyExistsException(GenreId genreId)
    : GenreException(genreId, $"Genre already exists under id {genreId}.");
