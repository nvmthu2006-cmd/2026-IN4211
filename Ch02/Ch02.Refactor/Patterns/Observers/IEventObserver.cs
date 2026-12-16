using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Observer nhận thông báo khi một sự kiện được tạo.</summary>
public interface IEventObserver
{
    void OnEventCreated(Event ev, Club club);
}
