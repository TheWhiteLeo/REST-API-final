using Domain.Games;

namespace Application.Games.Exceptions;

public abstract class GameException(GameId gameId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public GameId GameId { get; } = gameId;
}
