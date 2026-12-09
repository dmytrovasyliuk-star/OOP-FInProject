namespace Domain.Weapons;

public class WeaponImage
{
    public WeaponImageId Id { get; private set; } = null!;
    public string OriginalName { get; private set; } = string.Empty;
    public WeaponId WeaponId { get; private set; } = null!;
    public Weapon? Weapon { get; private set; }

    private WeaponImage() { }

    private WeaponImage(WeaponImageId id, WeaponId weaponId, string originalName)
    {
        Id = id;
        WeaponId = weaponId;
        OriginalName = originalName;
    }

    public static WeaponImage New(WeaponImageId id, WeaponId weaponId, string originalName)
        => new(id, weaponId, originalName);
}
