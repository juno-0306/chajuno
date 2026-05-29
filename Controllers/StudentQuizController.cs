using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Filters;
using MicroLearnEnglishLMS.Helpers;
using MicroLearnEnglishLMS.Models;
using MicroLearnEnglishLMS.Services;
using MicroLearnEnglishLMS.ViewModels;

namespace MicroLearnEnglishLMS.Controllers;

[StudentOnly]
public class StudentQuizController : BaseController
{
    private readonly AppDbContext _context;
    private readonly AdaptiveLearningService _adaptive;
    private readonly DashboardStatsService _stats;

    public StudentQuizController(
        ILogger<StudentQuizController> logger,
        AppDbContext context,
        AdaptiveLearningService adaptive,
        DashboardStatsService stats)
        : base(logger)
    {
        _context = context;
        _adaptive = adaptive;
        _stats = stats;
    }

    public Task<IActionResult> Index() =>
        SafeExecuteAsync(async () =>
        {
            var userId = HttpContext.Session.GetUserId()!.Value;
            var quizzes = await _stats.GetStudentQuizListAsync(userId);
            return View(quizzes);
        });

    public Task<IActionResult> Take(int? lessonId) =>
        SafeExecuteAsync(async () =>
        {
            if (lessonId is null)
                return NotFound();

            var lesson = await _context.Lessons
                .AsNoTracking()
                .Include(l => l.Quizzes)
                .ThenInclude(q => q.Questions)
                .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson is null)
                return NotFound();

            var quiz = lesson.Quizzes.FirstOrDefault();
            if (quiz is null || !quiz.Questions.Any())
            {
                TempData["Error"] = "This lesson does not have a quiz yet.";
                return RedirectToAction("Lesson", "Dashboard", new { id = lessonId });
            }

            var model = new QuizTakeViewModel
            {
                LessonId = lesson.Id,
                QuizId = quiz.Id,
                LessonTitle = lesson.Title,
                Questions = quiz.Questions.Select(q => new QuizQuestionViewModel
                {
                    QuestionId = q.Id,
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD
                }).ToList()
            };

            return View(model);
        });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Submit(int lessonId, int quizId, IFormCollection form) =>
        SafeExecuteAsync(async () =>
        {
            var userId = HttpContext.Session.GetUserId()!.Value;

            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .Include(q => q.Lesson)
                .FirstOrDefaultAsync(q => q.Id == quizId && q.LessonId == lessonId);

            if (quiz is null || !quiz.Questions.Any())
                return NotFound();

            var missingAnswers = new List<string>();
            foreach (var question in quiz.Questions)
            {
                var key = $"answer_{question.Id}";
                var value = form[key].ToString().Trim();
                if (string.IsNullOrEmpty(value))
                    missingAnswers.Add($"Question {question.Id}");
            }

            if (missingAnswers.Any())
            {
                TempData["Error"] = "Please answer all questions before submitting.";
                return RedirectToAction(nameof(Take), new { lessonId });
            }

            var correct = 0;
            foreach (var question in quiz.Questions)
            {
                var key = $"answer_{question.Id}";
                var selected = form[key].ToString().Trim().ToUpperInvariant();
                if (selected == question.CorrectAnswer.Trim().ToUpperInvariant())
                    correct++;
            }

            var total = quiz.Questions.Count;
            var scorePercent = total > 0 ? (int)Math.Round((double)correct / total * 100) : 0;

            _context.Results.Add(new Result
            {
                UserId = userId,
                QuizId = quizId,
                Score = scorePercent
            });
            await _context.SaveChangesAsync();

            var recommended = AdaptiveLearningService.GetRecommendedDifficulty(scorePercent);
            var nextLesson = await _adaptive.GetNextLessonAsync(lessonId, scorePercent);

            TempData["QuizScore"] = scorePercent;
            TempData["QuizCorrect"] = correct;
            TempData["QuizTotal"] = total;
            TempData["RecommendedDifficulty"] = recommended;
            TempData["Success"] = $"Quiz complete! You scored {scorePercent}% ({correct}/{total} correct).";

            if (nextLesson is not null && nextLesson.Id != lessonId)
            {
                TempData["Info"] = $"Based on your score, your next recommended lesson is: {nextLesson.Title} ({recommended} level).";
                return RedirectToAction("Lesson", "Dashboard", new { id = nextLesson.Id });
            }

            TempData["Info"] = $"Based on your score, continue with {recommended} level lessons.";
            return RedirectToAction("Index", "Dashboard");
        });
}
