using Domain.Weapons;

namespace Domain.Categories;

public class Category
{
    public CategoryId Id { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public ICollection<WeaponCategory> Weapons { get; private set; } = [];

    private Category() { }

    private Category(CategoryId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static Category New(CategoryId id, string name)
        => new(id, name, DateTime.UtcNow);
}
