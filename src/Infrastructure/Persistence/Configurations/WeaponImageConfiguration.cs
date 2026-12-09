using Domain.Weapons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class WeaponImageConfiguration : IEntityTypeConfiguration<WeaponImage>
{
    public void Configure(EntityTypeBuilder<WeaponImage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => new WeaponImageId(value));

        builder.Property(x => x.OriginalName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.WeaponId)
            .HasConversion(id => id.Value, value => new WeaponId(value));

        builder.HasOne(x => x.Weapon)
            .WithMany(w => w.Images)
            .HasForeignKey(x => x.WeaponId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
