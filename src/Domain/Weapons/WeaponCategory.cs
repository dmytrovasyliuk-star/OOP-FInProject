using Domain.Categories;

namespace Domain.Weapons;

public class WeaponCategory
{
    public CategoryId CategoryId { get; private set; } = null!;
    public Category? Category { get; private set; }

    public WeaponId WeaponId { get; private set; } = null!;
    public Weapon? Weapon { get; private set; }

    private WeaponCategory() { }

    private WeaponCategory(WeaponId weaponId, CategoryId categoryId)
    {
        WeaponId = weaponId;
        CategoryId = categoryId;
    }

    public static WeaponCategory New(WeaponId weaponId, CategoryId categoryId)
        => new(weaponId, categoryId);
}
