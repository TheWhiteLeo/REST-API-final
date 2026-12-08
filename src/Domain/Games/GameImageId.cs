namespace Domain.Games;

public record GameImageId(Guid Value)
{
    public static GameImageId New() => new(Guid.NewGuid());

    public static GameImageId Empty() => new(Guid.Empty);

    public override string ToString() => Value.ToString();
}
