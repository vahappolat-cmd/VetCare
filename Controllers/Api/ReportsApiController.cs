using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCareSystem.DTOs;
using VetCareSystem.Services.Interfaces;

namespace VetCareSystem.Controllers.Api;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/reports")]
public class ReportsApiController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsApiController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardReportDto>> GetDashboard()
    {
        return Ok(await _reportService.GetDashboardReportAsync());
    }

    [HttpGet("services")]
    public async Task<ActionResult<List<ServiceRevenueDto>>> GetServiceReports()
    {
        return Ok(await _reportService.GetServiceRevenueReportAsync());
    }
}
