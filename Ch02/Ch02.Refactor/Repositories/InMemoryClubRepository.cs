using System;
using System.Collections.Generic;
using System.Linq;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>
/// Repository lưu trữ câu lạc bộ trong bộ nhớ.
/// </summary>
public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _store = new();

    public IReadOnlyList<Club> GetAll()
    {
        return _store.AsReadOnly();
    }

    public Club? GetById(Guid id)
    {
        return _store.FirstOrDefault(c => c.Id == id);
    }

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _store.Add(club);
    }
}