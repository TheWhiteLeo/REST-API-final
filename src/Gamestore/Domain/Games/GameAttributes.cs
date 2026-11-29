namespace Domain.Games;

public sealed record GameAttributes
{
    public int? ReleaseYear { get; init; }

    public string? Developer { get; init; }

    public string? Publisher { get; init; }

    public string? AgeRating { get; init; }

    public static GameAttributes Empty() => new();

    public static GameAttributes New(
        int? releaseYear,
        string? developer,
        string? publisher,
        string? ageRating) => new()
        {
            ReleaseYear = releaseYear,
            Developer = developer,
            Publisher = publisher,
            AgeRating = ageRating,
        };
}
