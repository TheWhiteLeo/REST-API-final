using Domain.Games;

namespace Application.Games.Exceptions;

public class UnhandledGameException(GameId gameId, Exception innerException)
    : GameException(gameId, "Unexpected error occurred while processing game.", innerException);
