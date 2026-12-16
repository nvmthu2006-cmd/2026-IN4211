using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Tập hợp số liệu và giao việc định dạng cho report strategy.</summary>
public sealed class ReportService : IReportService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IEventRepository _events;

    public ReportService(
        IClubRepository clubs,
        IMemberRepository members,
        IEventRepository events)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _events = events ?? throw new ArgumentNullException(nameof(events));
    }

    public string Generate(IReportStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);

        var stats = _clubs.GetAll().Select(club =>
        {
            var events = _events.GetByClub(club.Id);
            return new ClubStat(
                club.Name,
                _members.GetByClub(club.Id).Count,
                events.Count,
                events.Sum(ev => ev.RegisteredMemberIds.Count),
                events.Sum(ev => ev.CheckedInMemberIds.Count));
        }).ToList();

        return strategy.Render(stats);
    }
}
