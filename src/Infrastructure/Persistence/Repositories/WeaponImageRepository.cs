using Application.Common.Interfaces.Repositories;
using Domain.Weapons;

namespace Infrastructure.Persistence.Repositories;

public class WeaponImageRepository(ApplicationDbContext context) : IWeaponImageRepository
{
    public async Task<WeaponImage> AddAsync(WeaponImage image, CancellationToken cancellationToken)
    {
        await context.WeaponImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return image;
    }
}
