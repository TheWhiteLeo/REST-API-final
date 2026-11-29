using Domain.Genres;

namespace Domain.Games;

public class GameGenre
{
    private GameGenre(GameId gameId, GenreId genreId)
    {
        GameId = gameId;
        GenreId = genreId;
    }

    public GameId GameId { get; }

    public Game? Game { get; private set; }

    public GenreId GenreId { get; }

    public Genre? Genre { get; private set; }

    public static GameGenre New(GameId gameId, GenreId genreId) => new(gameId, genreId);
}
