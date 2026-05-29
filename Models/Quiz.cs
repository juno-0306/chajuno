using System.ComponentModel.DataAnnotations;

namespace MicroLearnEnglishLMS.Models;

public class Quiz
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a lesson.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid lesson.")]
    [Display(Name = "Lesson")]
    public int LessonId { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Result> Results { get; set; } = new List<Result>();
}
