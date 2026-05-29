using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Filters;
using MicroLearnEnglishLMS.Models;

namespace MicroLearnEnglishLMS.Controllers;

[AdminOnly]
public class QuestionsController : Controller
{
    private readonly AppDbContext _context;

    public QuestionsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? quizId)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Include(q => q.Quiz)
            .ThenInclude(q => q!.Lesson)
            .AsQueryable();

        if (quizId.HasValue)
            query = query.Where(q => q.QuizId == quizId);

        ViewBag.QuizId = quizId;
        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Create(int? quizId)
    {
        await PopulateQuizzesAsync(quizId);
        return View(new Question { QuizId = quizId ?? 0, CorrectAnswer = "A" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("QuizId,QuestionText,OptionA,OptionB,OptionC,OptionD,CorrectAnswer")] Question question)
    {
        question.CorrectAnswer = question.CorrectAnswer.ToUpperInvariant();
        if (!ModelState.IsValid)
        {
            await PopulateQuizzesAsync(question.QuizId);
            return View(question);
        }

        _context.Add(question);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { quizId = question.QuizId });
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var question = await _context.Questions.FindAsync(id);
        if (question is null)
            return NotFound();

        await PopulateQuizzesAsync(question.QuizId);
        return View(question);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,QuizId,QuestionText,OptionA,OptionB,OptionC,OptionD,CorrectAnswer")] Question question)
    {
        if (id != question.Id)
            return NotFound();

        question.CorrectAnswer = question.CorrectAnswer.ToUpperInvariant();
        if (!ModelState.IsValid)
        {
            await PopulateQuizzesAsync(question.QuizId);
            return View(question);
        }

        _context.Update(question);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { quizId = question.QuizId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var question = await _context.Questions
            .AsNoTracking()
            .Include(q => q.Quiz)
            .ThenInclude(q => q!.Lesson)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
            return NotFound();

        return View(question);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question is not null)
        {
            var quizId = question.QuizId;
            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { quizId });
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateQuizzesAsync(int? selectedQuizId = null)
    {
        var quizzes = await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Lesson)
            .OrderBy(q => q.Lesson!.Title)
            .Select(q => new { q.Id, Title = q.Lesson!.Title + " (Quiz #" + q.Id + ")" })
            .ToListAsync();

        ViewBag.QuizId = new SelectList(quizzes, "Id", "Title", selectedQuizId);
    }
}
