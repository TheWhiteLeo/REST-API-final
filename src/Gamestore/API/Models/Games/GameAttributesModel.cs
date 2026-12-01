using Domain.Games;

namespace API.Models.Games;

public record GameAttributesModel(
    int? ReleaseYear,
    string? Developer,
    string? Publisher,
    string? AgeRating)
{
    public GameAttributes ToDomainModel()
        => GameAttributes.New(ReleaseYear, Developer, Publisher, AgeRating);
}
