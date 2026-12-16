using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Thực hiện nghiệp vụ sự kiện và phát thông báo cho observers.</summary>
public sealed class EventService : IEventService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IEventRepository _events;
    private readonly List<IEventObserver> _observers = new();

    public EventService(
        IClubRepository clubs,
        IMemberRepository members,
        IEventRepository events)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _events = events ?? throw new ArgumentNullException(nameof(events));
    }

    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IEventObserver observer)
    {
        _observers.Remove(observer);
    }

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Event title is required", nameof(title));

        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Title = title.Trim(),
            Date = date
        };

        _events.Add(ev);

        foreach (var observer in _observers.ToArray())
            observer.OnEventCreated(ev, club);

        return ev;
    }

    public void Register(Guid eventId, Guid memberId)
    {
        var ev = GetEvent(eventId);
        var member = _members.GetById(memberId)
            ?? throw new InvalidOperationException("Member not found");

        if (member.ClubId != ev.ClubId)
            throw new InvalidOperationException("Member does not belong to this club");

        if (!ev.Register(memberId))
            throw new InvalidOperationException("Member has already registered");
    }

    public void CheckIn(Guid eventId, Guid memberId)
    {
        var ev = GetEvent(eventId);
        _ = _members.GetById(memberId)
            ?? throw new InvalidOperationException("Member not found");
        ev.CheckIn(memberId);
    }

    private Event GetEvent(Guid eventId)
    {
        return _events.GetById(eventId)
            ?? throw new InvalidOperationException("Event not found");
    }
}
