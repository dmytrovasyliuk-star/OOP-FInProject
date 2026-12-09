namespace Domain.Weapons;

public record WeaponImageId(Guid Value)
{
    public static WeaponImageId New() => new(Guid.NewGuid());
    public static WeaponImageId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
