using System;
using System.Collections.Generic;
using System.Linq;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>
/// Repository lưu trữ thành viên trong bộ nhớ.
/// </summary>
public class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _store = new();

    public IReadOnlyList<Member> GetByClub(Guid clubId)
    {
        return _store
            .Where(m => m.ClubId == clubId)
            .ToList();
    }

    public Member? GetById(Guid id)
    {
        return _store.FirstOrDefault(m => m.Id == id);
    }

    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        _store.Add(member);
    }
}