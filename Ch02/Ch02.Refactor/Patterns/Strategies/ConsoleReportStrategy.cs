using System.Text;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Chiến lược hiển thị báo cáo dạng văn bản trên Console.</summary>
public sealed class ConsoleReportStrategy : IReportStrategy
{
    public string Name => "Console";

    public string Render(IReadOnlyList<ClubStat> stats)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Club | Members | Events | Registered | Checked-in");

        foreach (var item in stats)
        {
            builder.AppendLine(
                $"{item.ClubName} | {item.Members} | {item.Events} | {item.Registered} | {item.CheckedIn}");
        }

        return builder.ToString();
    }
}
