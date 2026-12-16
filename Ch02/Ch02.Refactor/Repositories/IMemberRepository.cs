using System;
using System.Collections.Generic;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>
/// Interface quản lý lưu trữ thành viên.
/// </summary>
public interface IMemberRepository
{
    IReadOnlyList<Member> GetByClub(Guid clubId);

    Member? GetById(Guid id);

    void Add(Member member);
}