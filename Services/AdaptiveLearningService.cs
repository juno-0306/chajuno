using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Models;

namespace MicroLearnEnglishLMS.Services;

public class AdaptiveLearningService
{
    private readonly AppDbContext _context;

    public AdaptiveLearningService(AppDbContext context)
    {
        _context = context;
    }

    public static string GetRecommendedDifficulty(int scorePercent) =>
        DifficultyLevels.FromScore(scorePercent);

    public async Task<Lesson?> GetNextLessonAsync(int currentLessonId, int scorePercent)
    {
        var targetDifficulty = GetRecommendedDifficulty(scorePercent);

        var next = await _context.Lessons
            .AsNoTracking()
            .Where(l => l.DifficultyLevel == targetDifficulty && l.Id > currentLessonId)
            .OrderBy(l => l.Id)
            .FirstOrDefaultAsync();

        if (next is not null)
            return next;

        return await _context.Lessons
            .AsNoTracking()
            .Where(l => l.DifficultyLevel == targetDifficulty)
            .OrderBy(l => l.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<int?> GetLatestScorePercentAsync(int userId)
    {
        return await _context.Results
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Id)
            .Select(r => (int?)r.Score)
            .FirstOrDefaultAsync();
    }
}
