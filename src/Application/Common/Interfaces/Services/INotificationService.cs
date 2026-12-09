using Domain.Weapons;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task SendWeaponCreatedNotificationAsync(Weapon weapon, CancellationToken cancellationToken);
}
