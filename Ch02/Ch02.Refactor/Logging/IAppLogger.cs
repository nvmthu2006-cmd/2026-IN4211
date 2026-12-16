namespace EduHub.Ch02.Logging;

/// <summary>Abstraction dùng để ghi nhật ký ứng dụng.</summary>
public interface IAppLogger
{
    /// <summary>Ghi một thông điệp thông tin.</summary>
    void Info(string message);
}
