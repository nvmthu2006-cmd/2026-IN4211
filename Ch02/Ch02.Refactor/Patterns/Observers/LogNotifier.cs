using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Observer ghi nhật ký khi sự kiện mới được tạo.</summary>
public sealed class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    public LogNotifier(IAppLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void OnEventCreated(Event ev, Club club)
    {
        _logger.Info($"Event created: {ev.Title} for club {club.Name}");
    }
}
