using Domain.Categories;
using Domain.Weapons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class WeaponCategoryConfiguration : IEntityTypeConfiguration<WeaponCategory>
{
    public void Configure(EntityTypeBuilder<WeaponCategory> builder)
    {
        builder.HasKey(x => new { x.CategoryId, x.WeaponId });

        builder.Property(x => x.CategoryId)
            .HasConversion(id => id.Value, value => new CategoryId(value));

        builder.Property(x => x.WeaponId)
            .HasConversion(id => id.Value, value => new WeaponId(value));

        builder.HasOne(x => x.Weapon)
            .WithMany(w => w.Categories)
            .HasForeignKey(x => x.WeaponId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Category)
            .WithMany(c => c.Weapons)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
