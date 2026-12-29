using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

public class InMemoryMemberRepository : IMemberRepository
{
    private static readonly List<Member> _members = new();
    private static readonly object _lock = new();

    public Task<IEnumerable<Member>> GetByClubIdAsync(Guid clubId, CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Member>>(_members.Where(m => m.ClubId == clubId).ToList());
        }
    }

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_members.FirstOrDefault(m => m.Id == id));
        }
    }

    public Task AddAsync(Member member, CancellationToken ct = default)
    {
        lock (_lock)
        {
            _members.Add(member);
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var item = _members.FirstOrDefault(m => m.Id == id);
            if (item is not null)
                _members.Remove(item);
        }
        return Task.CompletedTask;
    }
}