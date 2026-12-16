using System;
using System.Collections.Generic;
using System.Linq;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>
/// Repository lưu trữ sự kiện trong bộ nhớ.
/// </summary>
public class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _store = new();

    public IReadOnlyList<Event> GetByClub(Guid clubId)
    {
        return _store
            .Where(e => e.ClubId == clubId)
            .ToList();
    }

    public Event? GetById(Guid id)
    {
        return _store.FirstOrDefault(e => e.Id == id);
    }

    public void Add(Event ev)
    {
        ArgumentNullException.ThrowIfNull(ev);
        _store.Add(ev);
    }
}