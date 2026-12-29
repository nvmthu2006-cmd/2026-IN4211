using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

public class InMemoryClubRepository : IClubRepository
{
    private static readonly List<Club> _clubs = new();
    private static readonly object _lock = new();

    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Club>>(_clubs.ToList());
        }
    }

    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_clubs.FirstOrDefault(c => c.Id == id));
        }
    }

    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        lock (_lock)
        {
            _clubs.Add(club);
        }
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var index = _clubs.FindIndex(c => c.Id == club.Id);
            if (index >= 0)
                _clubs[index] = club;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var item = _clubs.FirstOrDefault(c => c.Id == id);
            if (item is not null)
                _clubs.Remove(item);
        }
        return Task.CompletedTask;
    }
}