namespace Domain.Games;

public class Game
{
    private Game()
    {
        Id = GameId.Empty();
        Title = string.Empty;
        Description = string.Empty;
        Attributes = GameAttributes.Empty();
    }

    private Game(
        GameId id,
        string title,
        string description,
        DateTime createdAt,
        DateTime? updatedAt,
        GameAttributes attributes,
        ICollection<GameGenre> genres)
    {
        Id = id;
        Title = title;
        Description = description;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Attributes = attributes;
        Genres = genres;
    }

    public GameId Id { get; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public DateTime CreatedAt { get; }

    public DateTime? UpdatedAt { get; private set; }

    public GameAttributes Attributes { get; private set; }

    public ICollection<GameGenre>? Genres { get; private set; } = [];

    public ICollection<GameImage>? Images { get; private set; } = [];

    public static Game New(
        GameId id,
        string title,
        string description,
        GameAttributes? attributes = null,
        ICollection<GameGenre>? genres = null)
        => new(
            id,
            title,
            description,
            DateTime.UtcNow,
            null,
            attributes ?? GameAttributes.Empty(),
            genres ?? []);

    public void UpdateDetails(string title, string description, GameAttributes? attributes = null)
    {
        Title = title;
        Description = description;
        Attributes = attributes ?? GameAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}
