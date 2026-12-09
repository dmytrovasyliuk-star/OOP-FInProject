using Application.Common.Interfaces.Repositories;
using Domain.Weapons;

namespace Infrastructure.Persistence.Repositories;

public class WeaponCategoryRepository(ApplicationDbContext context) : IWeaponCategoryRepository
{
    public async Task AddRangeAsync(IEnumerable<WeaponCategory> links, CancellationToken cancellationToken)
    {
        await context.WeaponCategories.AddRangeAsync(links, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRangeAsync(IEnumerable<WeaponCategory> links, CancellationToken cancellationToken)
    {
        context.WeaponCategories.RemoveRange(links);
        await context.SaveChangesAsync(cancellationToken);
    }
}
