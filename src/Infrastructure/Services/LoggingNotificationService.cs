using Application.Common.Interfaces.Services;
using Domain.Weapons;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class LoggingNotificationService(ILogger<LoggingNotificationService> logger) : INotificationService
{
    public Task SendWeaponCreatedNotificationAsync(Weapon weapon, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Notification: New weapon created — Id: {WeaponId}, Title: {Title}",
            weapon.Id.Value,
            weapon.Title);

        return Task.CompletedTask;
    }
}
