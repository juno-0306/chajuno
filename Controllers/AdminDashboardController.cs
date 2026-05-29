using Microsoft.AspNetCore.Mvc;
using MicroLearnEnglishLMS.Filters;
using MicroLearnEnglishLMS.Services;

namespace MicroLearnEnglishLMS.Controllers;

[AdminOnly]
public class AdminDashboardController : BaseController
{
    private readonly DashboardStatsService _stats;

    public AdminDashboardController(
        ILogger<AdminDashboardController> logger,
        DashboardStatsService stats)
        : base(logger)
    {
        _stats = stats;
    }

    public Task<IActionResult> Index() =>
        SafeExecuteAsync(async () =>
        {
            var model = await _stats.GetAdminDashboardAsync();
            return View(model);
        });
}
