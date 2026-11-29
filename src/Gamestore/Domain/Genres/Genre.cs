using Domain.Games;

namespace Domain.Genres;

public class Genre
{
    private Genre(GenreId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public GenreId Id { get; }

    public string Name { get; private set; }

    public DateTime CreatedAt { get; }

    public ICollection<GameGenre>? Games { get; private set; } = [];

    public static Genre New(GenreId id, string name) => new(id, name, DateTime.UtcNow);

    public static Genre New(string name) => New(GenreId.New(), name);

    public void UpdateName(string name)
    {
        Name = name;
    }
}
