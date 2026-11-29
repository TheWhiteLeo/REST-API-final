using Domain.Games;

namespace Application.Games.Exceptions;

public class GameNotFoundException(GameId gameId)
    : GameException(gameId, $"Game under id {gameId} was not found.");
