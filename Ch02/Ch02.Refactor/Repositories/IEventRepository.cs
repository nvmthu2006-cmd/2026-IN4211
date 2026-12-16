using System;
using System.Collections.Generic;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>
/// Interface quản lý lưu trữ sự kiện.
/// </summary>
public interface IEventRepository
{
    IReadOnlyList<Event> GetByClub(Guid clubId);

    Event? GetById(Guid id);

    void Add(Event ev);
}