namespace MicroLearnEnglishLMS.ViewModels;

public class QuizTakeViewModel
{
    public int LessonId { get; set; }
    public int QuizId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public List<QuizQuestionViewModel> Questions { get; set; } = [];
}

public class QuizQuestionViewModel
{
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
}
