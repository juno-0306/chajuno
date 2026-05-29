using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Filters;
using MicroLearnEnglishLMS.Helpers;
using MicroLearnEnglishLMS.Services;

namespace MicroLearnEnglishLMS.Controllers;

[StudentOnly]
public class DashboardController : BaseController
{
    private readonly AppDbContext _context;
    private readonly DashboardStatsService _stats;

    public DashboardController(
        ILogger<DashboardController> logger,
        AppDbContext context,
        DashboardStatsService stats)
        : base(logger)
    {
        _context = context;
        _stats = stats;
    }

    public Task<IActionResult> Index() =>
        SafeExecuteAsync(async () =>
        {
            var userId = HttpContext.Session.GetUserId()!.Value;
            var model = await _stats.GetStudentDashboardAsync(userId);
            return View(model);
        });

    public Task<IActionResult> Lessons() =>
        SafeExecuteAsync(async () =>
        {
            var userId = HttpContext.Session.GetUserId()!.Value;
            var model = await _stats.GetStudentDashboardAsync(userId);
            return View(model);
        });

    public Task<IActionResult> Lesson(int? id) =>
        SafeExecuteAsync(async () =>
        {
            if (id is null)
                return NotFound();

            var lesson = await _context.Lessons
                .AsNoTracking()
                .Include(l => l.Quizzes)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lesson is null)
                return NotFound();

            ViewBag.HasQuiz = lesson.Quizzes.Any();
            return View(lesson);
        });
}
