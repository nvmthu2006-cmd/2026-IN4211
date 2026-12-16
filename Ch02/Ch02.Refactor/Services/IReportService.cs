using EduHub.Ch02.Patterns.Strategies;

namespace EduHub.Ch02.Services;

/// <summary>Các nghiệp vụ tạo báo cáo.</summary>
public interface IReportService
{
    string Generate(IReportStrategy strategy);
}
