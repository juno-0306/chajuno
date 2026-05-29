using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Filters;
using MicroLearnEnglishLMS.Models;

namespace MicroLearnEnglishLMS.Controllers;

[AdminOnly]
public class QuizzesController : Controller
{
    private readonly AppDbContext _context;

    public QuizzesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var quizzes = await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Lesson)
            .ToListAsync();

        return View(quizzes);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var quiz = await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Lesson)
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quiz is null)
            return NotFound();

        return View(quiz);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateLessonsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LessonId")] Quiz quiz)
    {
        if (ModelState.IsValid)
        {
            _context.Add(quiz);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await PopulateLessonsAsync(quiz.LessonId);
        return View(quiz);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var quiz = await _context.Quizzes.FindAsync(id);
        if (quiz is null)
            return NotFound();

        await PopulateLessonsAsync(quiz.LessonId);
        return View(quiz);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,LessonId")] Quiz quiz)
    {
        if (id != quiz.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(quiz);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await PopulateLessonsAsync(quiz.LessonId);
        return View(quiz);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var quiz = await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Lesson)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quiz is null)
            return NotFound();

        return View(quiz);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var quiz = await _context.Quizzes.FindAsync(id);
        if (quiz is not null)
        {
            _context.Quizzes.Remove(quiz);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLessonsAsync(int? selectedId = null)
    {
        var lessons = await _context.Lessons
            .AsNoTracking()
            .OrderBy(l => l.Title)
            .Select(l => new { l.Id, l.Title })
            .ToListAsync();

        ViewBag.LessonId = new SelectList(lessons, "Id", "Title", selectedId);
    }
}
