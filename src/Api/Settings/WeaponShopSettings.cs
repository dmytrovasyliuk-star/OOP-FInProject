namespace Api.Settings;

public class WeaponShopSettings
{
    public const string SectionName = "WeaponShop";

    public string StoreName { get; set; } = "Armory Tactical";
    public string[] AllowedOrigins { get; set; } = [];
}
