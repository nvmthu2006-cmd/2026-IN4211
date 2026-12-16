namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Chiến lược định dạng báo cáo câu lạc bộ.</summary>
public interface IReportStrategy
{
    string Name { get; }
    string Render(IReadOnlyList<ClubStat> stats);
}
