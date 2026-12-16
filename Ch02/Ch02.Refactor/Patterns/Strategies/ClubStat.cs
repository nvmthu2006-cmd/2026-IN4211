namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Dữ liệu thống kê của một câu lạc bộ.</summary>
public sealed record ClubStat(
    string ClubName,
    int Members,
    int Events,
    int Registered,
    int CheckedIn);
