namespace EduHub.Application.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}