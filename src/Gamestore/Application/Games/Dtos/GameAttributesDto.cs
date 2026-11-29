using Domain.Games;

namespace Application.Games.Dtos;

public record GameAttributesDto(
    int? ReleaseYear,
    string? Developer,
    string? Publisher,
    string? AgeRating)
{
    public static GameAttributesDto FromDomainModel(GameAttributes attributes)
        => new(
            attributes.ReleaseYear,
            attributes.Developer,
            attributes.Publisher,
            attributes.AgeRating);

    public GameAttributes ToDomainModel()
        => GameAttributes.New(ReleaseYear, Developer, Publisher, AgeRating);
}
