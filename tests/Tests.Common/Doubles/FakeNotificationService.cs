using Application.Common.Interfaces.Services;
using Domain.Weapons;

namespace Tests.Common.Doubles;

public class FakeNotificationService : INotificationService
{
    private readonly List<Weapon> _sentNotifications = [];

    public IReadOnlyList<Weapon> SentNotifications => _sentNotifications;

    public Task SendWeaponCreatedNotificationAsync(Weapon weapon, CancellationToken cancellationToken)
    {
        _sentNotifications.Add(weapon);
        return Task.CompletedTask;
    }

    public void Clear() => _sentNotifications.Clear();
}
