namespace Domain.Weapons;

public record WeaponId(Guid Value)
{
    public static WeaponId New() => new(Guid.NewGuid());
    public static WeaponId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
