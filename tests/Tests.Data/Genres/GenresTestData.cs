using Domain.Genres;

namespace Tests.Data.Genres;

public static class GenresTestData
{
    public static Genre FirstTestGenre() => Genre.New(GenreId.New(), "Action");

    public static Genre SecondTestGenre() => Genre.New(GenreId.New(), "Role-Playing");

    public static Genre ThirdTestGenre() => Genre.New(GenreId.New(), "Strategy");

    public static Genre FourthTestGenre() => Genre.New(GenreId.New(), "Indie");
}
