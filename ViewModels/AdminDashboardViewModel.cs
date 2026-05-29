namespace MicroLearnEnglishLMS.ViewModels;

public class AdminDashboardViewModel
{
    public List<StudentScoreRowViewModel> StudentScores { get; set; } = [];
    public int TotalStudents { get; set; }
    public int TotalLessons { get; set; }
    public int TotalQuizAttempts { get; set; }
    public int OverallAverageScore { get; set; }
    public int PassRate { get; set; }
}

public class StudentScoreRowViewModel
{
    public string StudentName { get; set; } = string.Empty;
    public string LessonTitle { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public int Score { get; set; }
}

public class StudentQuizItemViewModel
{
    public int LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public int QuizId { get; set; }
    public bool IsCompleted { get; set; }
}
