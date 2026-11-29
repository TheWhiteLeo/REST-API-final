namespace Domain.Games;

public class GameImage
{
    private GameImage(GameImageId id, string originalName, GameId gameId)
    {
        Id = id;
        OriginalName = originalName;
        GameId = gameId;
    }

    public GameImageId Id { get; }

    public string OriginalName { get; }

    public GameId GameId { get; }

    public Game? Game { get; private set; }

    public static GameImage New(GameImageId id, string originalName, GameId gameId)
        => new(id, originalName, gameId);

    public string GetFilePath() => $"{GameId}/{Id}{Path.GetExtension(OriginalName)}";
}
