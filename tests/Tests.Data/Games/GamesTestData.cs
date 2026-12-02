using Domain.Games;
using Domain.Genres;

namespace Tests.Data.Games;

public static class GamesTestData
{
    public static Game FirstTestGame(params GenreId[] genreIds)
    {
        var gameId = GameId.New();
        var links = genreIds.Select(genreId => GameGenre.New(gameId, genreId)).ToList();

        return Game.New(
            gameId,
            "The Witcher 3: Wild Hunt",
            "Story-driven open-world RPG set in a dark fantasy universe.",
            GameAttributes.New(2015, "CD Projekt Red", "CD Projekt", "18+"),
            links);
    }

    public static Game SecondTestGame(params GenreId[] genreIds)
    {
        var gameId = GameId.New();
        var links = genreIds.Select(genreId => GameGenre.New(gameId, genreId)).ToList();

        return Game.New(
            gameId,
            "Hades",
            "Rogue-like dungeon crawler where you defy the god of the dead.",
            GameAttributes.New(2020, "Supergiant Games", "Supergiant Games", "12+"),
            links);
    }

    public static Game ThirdTestGame(params GenreId[] genreIds)
    {
        var gameId = GameId.New();
        var links = genreIds.Select(genreId => GameGenre.New(gameId, genreId)).ToList();

        return Game.New(
            gameId,
            "Civilization VI",
            "Turn-based strategy game where you build an empire to stand the test of time.",
            GameAttributes.New(2016, "Firaxis Games", "2K Games", "12+"),
            links);
    }

    public static Game FourthTestGame(params GenreId[] genreIds)
    {
        var gameId = GameId.New();
        var links = genreIds.Select(genreId => GameGenre.New(gameId, genreId)).ToList();

        return Game.New(
            gameId,
            "Hollow Knight",
            "Challenging hand-drawn 2D action-adventure through an ancient insect kingdom.",
            GameAttributes.New(2017, "Team Cherry", "Team Cherry", "7+"),
            links);
    }
}
