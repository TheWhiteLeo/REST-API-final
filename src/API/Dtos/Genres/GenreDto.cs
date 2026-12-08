using Domain.Genres;

namespace API.Dtos.Genres;

public record GenreDto(Guid Id, string Name, DateTime CreatedAt)
{
    public static GenreDto FromDomainModel(Genre genre)
        => new(genre.Id.Value, genre.Name, genre.CreatedAt);
}
