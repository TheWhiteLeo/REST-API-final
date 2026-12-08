using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using LanguageExt;
using MediatR;

namespace Application.Games.Commands;

public record UploadGameImageCommand : IRequest<Either<GameException, GameImage>>
{
    public required Guid GameId { get; init; }

    public required string OriginalName { get; init; }

    public required Stream FileStream { get; init; }
}

public class UploadGameImageCommandHandler(
    IGameRepository gameRepository,
    IGameImageRepository gameImageRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadGameImageCommand, Either<GameException, GameImage>>
{
    public async Task<Either<GameException, GameImage>> Handle(
        UploadGameImageCommand request,
        CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var existingGame = await gameRepository.GetByIdAsync(gameId, cancellationToken);

        return await existingGame.MatchAsync(
            game => CreateAndUploadAsync(game.Id, request.OriginalName, request.FileStream, cancellationToken),
            () => new GameNotFoundException(gameId));
    }

    private async Task<Either<GameException, GameImage>> CreateAndUploadAsync(
        GameId gameId,
        string originalName,
        Stream fileStream,
        CancellationToken cancellationToken)
    {
        try
        {
            var image = GameImage.New(GameImageId.New(), originalName, gameId);
            var created = await gameImageRepository.AddAsync(image, cancellationToken);

            await fileStorage.UploadAsync(created.GetFilePath(), fileStream, cancellationToken);

            return created;
        }
        catch (Exception exception)
        {
            return new UnhandledGameException(gameId, exception);
        }
    }
}
