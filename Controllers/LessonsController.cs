using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Filters;
using MicroLearnEnglishLMS.Models;

namespace MicroLearnEnglishLMS.Controllers;

[AdminOnly]
public class LessonsController : Controller
{
    private readonly AppDbContext _context;

    public LessonsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Lessons.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var lesson = await _context.Lessons
            .AsNoTracking()
            .Include(l => l.Quizzes)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lesson is null)
            return NotFound();

        return View(lesson);
    }

    public IActionResult Create()
    {
        PopulateDifficulties();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Content,DifficultyLevel")] Lesson lesson)
    {
        if (ModelState.IsValid)
        {
            _context.Add(lesson);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        PopulateDifficulties(lesson.DifficultyLevel);
        return View(lesson);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson is null)
            return NotFound();

        PopulateDifficulties(lesson.DifficultyLevel);
        return View(lesson);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,DifficultyLevel")] Lesson lesson)
    {
        if (id != lesson.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(lesson);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        PopulateDifficulties(lesson.DifficultyLevel);
        return View(lesson);
    }

    private void PopulateDifficulties(string? selected = null)
    {
        ViewBag.DifficultyLevel = new SelectList(DifficultyLevels.All, selected);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var lesson = await _context.Lessons.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        if (lesson is null)
            return NotFound();

        return View(lesson);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson is not null)
        {
            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
