using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/admin/reports")]
[Authorize(Roles = "Admin")]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    // GET api/v1/admin/reports/standard?from=2024-01-01&to=2024-12-31
    [HttpGet("standard")]
    public async Task<IActionResult> GetStandardReport([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var report = await _reportService.GetStandardReportAsync(from, to);
        return Ok(ApiResponse<object>.Ok(report));
    }

    // GET api/v1/admin/reports/advanced (leaderboard + summary)
    [HttpGet("advanced")]
    public async Task<IActionResult> GetAdvancedReport([FromQuery] int topN = 10)
    {
        var leaderboard = await _reportService.GetLeaderboardAsync(topN);
        return Ok(ApiResponse<object>.Ok(leaderboard));
    }

    // GET api/v1/admin/reports/export?from=...&to=...
    [HttpGet("export")]
    public async Task<IActionResult> ExportReport([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var csvBytes = await _reportService.ExportReportToExcelAsync(from, to);
        return File(csvBytes, "text/csv", $"report_{from:yyyyMMdd}_{to:yyyyMMdd}.csv");
    }

    // GET api/v1/admin/leaderboard
    [HttpGet("/api/v1/admin/leaderboard")]
    public async Task<IActionResult> GetLeaderboard()
    {
        var leaderboard = await _reportService.GetLeaderboardAsync();
        return Ok(ApiResponse<object>.Ok(leaderboard));
    }
}
