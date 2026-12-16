using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;

namespace EduHub.Ch02.Services;

/// <summary>Các nghiệp vụ quản lý sự kiện.</summary>
public interface IEventService
{
    void Subscribe(IEventObserver observer);
    void Unsubscribe(IEventObserver observer);
    Event CreateEvent(Guid clubId, string title, DateTime date);
    void Register(Guid eventId, Guid memberId);
    void CheckIn(Guid eventId, Guid memberId);
}
