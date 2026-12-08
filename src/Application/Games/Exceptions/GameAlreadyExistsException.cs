using Domain.Games;

namespace Application.Games.Exceptions;

public class GameAlreadyExistsException(GameId gameId)
    : GameException(gameId, $"Game already exists under id {gameId}.");
