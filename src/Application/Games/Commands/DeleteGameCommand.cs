using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using LanguageExt;
using MediatR;

namespace Application.Games.Commands;

public record DeleteGameCommand : IRequest<Either<GameException, Game>>
{
    public required Guid GameId { get; init; }
}

public class DeleteGameCommandHandler(IGameRepository gameRepository)
    : IRequestHandler<DeleteGameCommand, Either<GameException, Game>>
{
    public async Task<Either<GameException, Game>> Handle(
        DeleteGameCommand request,
        CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var existingGame = await gameRepository.GetByIdAsync(gameId, cancellationToken);

        return await existingGame.MatchAsync(
            game => DeleteEntityAsync(game, cancellationToken),
            () => new GameNotFoundException(gameId));
    }

    private async Task<Either<GameException, Game>> DeleteEntityAsync(
        Game game,
        CancellationToken cancellationToken)
    {
        try
        {
            return await gameRepository.DeleteAsync(game, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledGameException(game.Id, exception);
        }
    }
}
