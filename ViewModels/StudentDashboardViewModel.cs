using MicroLearnEnglishLMS.Models;

namespace MicroLearnEnglishLMS.ViewModels;

public class StudentDashboardViewModel
{
    public List<Lesson> Lessons { get; set; } = [];
    public HashSet<int> CompletedLessonIds { get; set; } = [];
    public int AverageScore { get; set; }
    public int CompletedLessonsCount { get; set; }
    public int TotalLessons { get; set; }
    public int ProgressPercentage { get; set; }
    public int? LatestScore { get; set; }
    public string RecommendedDifficulty { get; set; } = string.Empty;
}
