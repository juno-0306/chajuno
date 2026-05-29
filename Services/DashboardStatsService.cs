using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.ViewModels;

namespace MicroLearnEnglishLMS.Services;

public class DashboardStatsService
{
    private readonly AppDbContext _context;

    public DashboardStatsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StudentDashboardViewModel> GetStudentDashboardAsync(int userId)
    {
        var totalLessons = await _context.Lessons.CountAsync();

        var completedLessonIds = await _context.Results
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .Select(r => r.Quiz.LessonId)
            .Distinct()
            .ToListAsync();

        var scores = await _context.Results
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .Select(r => r.Score)
            .ToListAsync();

        var averageScore = scores.Count > 0 ? (int)Math.Round(scores.Average()) : 0;
        var completedCount = completedLessonIds.Count;
        var progress = totalLessons > 0
            ? (int)Math.Round((double)completedCount / totalLessons * 100)
            : 0;

        var latestScore = scores.Count > 0
            ? await _context.Results
                .AsNoTracking()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.Id)
                .Select(r => (int?)r.Score)
                .FirstOrDefaultAsync()
            : null;

        var lessons = await _context.Lessons
            .AsNoTracking()
            .OrderBy(l => l.DifficultyLevel)
            .ThenBy(l => l.Id)
            .ToListAsync();

        var recommended = latestScore.HasValue
            ? AdaptiveLearningService.GetRecommendedDifficulty(latestScore.Value)
            : DifficultyLevels.Easy;

        return new StudentDashboardViewModel
        {
            Lessons = lessons,
            CompletedLessonIds = completedLessonIds.ToHashSet(),
            AverageScore = averageScore,
            CompletedLessonsCount = completedCount,
            TotalLessons = totalLessons,
            ProgressPercentage = progress,
            LatestScore = latestScore,
            RecommendedDifficulty = recommended
        };
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        var studentScores = await (
            from r in _context.Results.AsNoTracking()
            join u in _context.Users.AsNoTracking() on r.UserId equals u.Id
            join q in _context.Quizzes.AsNoTracking() on r.QuizId equals q.Id
            join l in _context.Lessons.AsNoTracking() on q.LessonId equals l.Id
            orderby r.Id descending
            select new StudentScoreRowViewModel
            {
                StudentName = u.Username,
                LessonTitle = l.Title,
                Score = r.Score,
                DifficultyLevel = l.DifficultyLevel
            }).ToListAsync();

        var allScores = await _context.Results.AsNoTracking().Select(r => r.Score).ToListAsync();
        var studentCount = await _context.Users.AsNoTracking().CountAsync(u => u.Role == Roles.Student);
        var lessonCount = await _context.Lessons.AsNoTracking().CountAsync();
        var quizAttempts = allScores.Count;

        return new AdminDashboardViewModel
        {
            StudentScores = studentScores,
            TotalStudents = studentCount,
            TotalLessons = lessonCount,
            TotalQuizAttempts = quizAttempts,
            OverallAverageScore = allScores.Count > 0 ? (int)Math.Round(allScores.Average()) : 0,
            PassRate = allScores.Count > 0
                ? (int)Math.Round(allScores.Count(s => s >= 50) / (double)allScores.Count * 100)
                : 0
        };
    }

    public async Task<List<StudentQuizItemViewModel>> GetStudentQuizListAsync(int userId)
    {
        var completedQuizIds = await _context.Results
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .Select(r => r.QuizId)
            .Distinct()
            .ToListAsync();

        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(l => l.Quizzes)
            .Where(l => l.Quizzes.Any())
            .OrderBy(l => l.Id)
            .ToListAsync();

        return lessons.Select(l =>
        {
            var quiz = l.Quizzes.First();
            return new StudentQuizItemViewModel
            {
                LessonId = l.Id,
                LessonTitle = l.Title,
                DifficultyLevel = l.DifficultyLevel,
                QuizId = quiz.Id,
                IsCompleted = completedQuizIds.Contains(quiz.Id)
            };
        }).ToList();
    }
}
