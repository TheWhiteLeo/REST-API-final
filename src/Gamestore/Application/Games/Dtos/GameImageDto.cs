using Domain.Games;

namespace Application.Games.Dtos;

public record GameImageDto(Guid Id, string OriginalName, Guid GameId, string FilePath)
{
    public static GameImageDto FromDomainModel(GameImage image)
        => new(image.Id.Value, image.OriginalName, image.GameId.Value, image.GetFilePath());
}
