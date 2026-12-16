using System;
using System.Collections.Generic;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>
/// Interface quản lý lưu trữ câu lạc bộ.
/// </summary>
public interface IClubRepository
{
    IReadOnlyList<Club> GetAll();

    Club? GetById(Guid id);

    void Add(Club club);
}