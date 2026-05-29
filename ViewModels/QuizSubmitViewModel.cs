namespace MicroLearnEnglishLMS.ViewModels;

public class QuizSubmitViewModel
{
    public int LessonId { get; set; }
    public int QuizId { get; set; }
    public Dictionary<int, string> Answers { get; set; } = new();
}
