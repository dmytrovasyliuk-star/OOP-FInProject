namespace Domain.Weapons;

public class Weapon
{
    public WeaponId Id { get; private set; } = null!;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public WeaponSpecifications Specifications { get; private set; } = WeaponSpecifications.Empty();

    public ICollection<WeaponCategory> Categories { get; private set; } = [];
    public ICollection<WeaponImage> Images { get; private set; } = [];

    private Weapon() { }

    private Weapon(
        WeaponId id,
        string title,
        string description,
        WeaponSpecifications specifications,
        DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Specifications = specifications;
        CreatedAt = createdAt;
    }

    public static Weapon New(
        WeaponId id,
        string title,
        string description,
        WeaponSpecifications? specifications = null)
        => new(id, title, description, specifications ?? WeaponSpecifications.Empty(), DateTime.UtcNow);

    public void UpdateDetails(
        string title,
        string description,
        WeaponSpecifications? specifications)
    {
        Title = title;
        Description = description;
        Specifications = specifications ?? WeaponSpecifications.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}
