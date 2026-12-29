using EduHub.Application.Interfaces;

namespace EduHub.Infrastructure.Persistence;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}