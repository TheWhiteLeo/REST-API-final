using Application.Genres.Dtos;
using Domain.Games;

namespace Application.Games.Dtos;

public record GameDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    GameAttributesDto Attributes,
    IReadOnlyList<GenreDto> Genres,
    IReadOnlyList<GameImageDto> Images)
{
    public static GameDto FromDomainModel(Game game)
    {
        var genres = game.Genres?
            .Where(g => g.Genre is not null)
            .Select(g => GenreDto.FromDomainModel(g.Genre!))
            .ToList() ?? [];

        var images = game.Images?
            .Select(GameImageDto.FromDomainModel)
            .ToList() ?? [];

        return new GameDto(
            game.Id.Value,
            game.Title,
            game.Description,
            game.CreatedAt,
            game.UpdatedAt,
            GameAttributesDto.FromDomainModel(game.Attributes),
            genres,
            images);
    }
}
