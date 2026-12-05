using Application.Common.Interfaces.Services;
using Domain.Games;

namespace Tests.Common.TestDoubles;

public class TestNotificationService : INotificationService
{
    private readonly List<Game> _notifiedGames = [];

    public IReadOnlyList<Game> NotifiedGames => _notifiedGames;

    public Task SendGameCreatedNotification(Game game, CancellationToken cancellationToken)
    {
        _notifiedGames.Add(game);
        return Task.CompletedTask;
    }
}