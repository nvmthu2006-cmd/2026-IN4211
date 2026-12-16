namespace EduHub.Ch02.Logging;

/// <summary>Ghi nhật ký nối tiếp vào một tệp văn bản.</summary>
public sealed class FileLogger : IAppLogger
{
    private readonly string _filePath;

    /// <summary>Khởi tạo logger với đường dẫn tệp.</summary>
    public FileLogger(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required", nameof(filePath));

        _filePath = filePath;
    }

    /// <inheritdoc />
    public void Info(string message)
    {
        File.AppendAllText(
            _filePath,
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
    }
}
