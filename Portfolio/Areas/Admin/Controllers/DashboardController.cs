using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;

namespace Portfolio.Areas.Admin.Controllers;

[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class DashboardController : AdminControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService) =>
        _dashboardService = dashboardService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Dashboard";

        var statistics = await _dashboardService.GetStatisticsAsync(cancellationToken);
        return View(statistics);
    }
}
