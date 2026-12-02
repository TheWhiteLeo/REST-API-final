using Domain.Games;

namespace Tests.Data.Games;

public static class GameImagesTestData
{
    public static GameImage FirstTestImage(GameId gameId)
        => GameImage.New(GameImageId.New(), "cover.png", gameId);

    public static byte[] SampleImageBytes()
        => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
}
