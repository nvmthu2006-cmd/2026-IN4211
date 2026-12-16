namespace EduHub.Ch02.Logging;

/// <summary>Ghi nhật ký ra cửa sổ Console.</summary>
public sealed class ConsoleLogger : IAppLogger
{
    /// <inheritdoc />
    public void Info(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}
