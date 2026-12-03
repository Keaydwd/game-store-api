using Domain.Games;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task SendGameCreatedNotification(Game game, CancellationToken cancellationToken);
}