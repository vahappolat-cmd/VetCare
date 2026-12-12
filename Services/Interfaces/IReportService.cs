using VetCareSystem.DTOs;

namespace VetCareSystem.Services.Interfaces;

public interface IReportService
{
    Task<DashboardReportDto> GetDashboardReportAsync();
    Task<List<ServiceRevenueDto>> GetServiceRevenueReportAsync();
}
