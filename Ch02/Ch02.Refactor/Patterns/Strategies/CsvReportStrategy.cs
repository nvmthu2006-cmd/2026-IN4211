using System.Text;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Chiến lược xuất báo cáo dạng CSV.</summary>
public sealed class CsvReportStrategy : IReportStrategy
{
    public string Name => "CSV";

    public string Render(IReadOnlyList<ClubStat> stats)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Club,Members,Events,Registered,CheckedIn");

        foreach (var item in stats)
        {
            string escapedName = item.ClubName.Replace("\"", "\"\"");
            builder.AppendLine(
                $"\"{escapedName}\",{item.Members},{item.Events},{item.Registered},{item.CheckedIn}");
        }

        return builder.ToString();
    }
}
