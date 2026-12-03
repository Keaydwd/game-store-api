using Application.Common.Interfaces.Services;
using Domain.Games;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class NotificationService(ILogger<NotificationService> logger) : INotificationService
{
    public Task SendGameCreatedNotification(Game game, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Notification: new game '{Title}' ({GameId}) was added to the store",
            game.Title,
            game.Id);

        return Task.CompletedTask;
    }
}