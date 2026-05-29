using System.ComponentModel.DataAnnotations;

namespace MicroLearnEnglishLMS.Models;

public class Lesson
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Difficulty Level")]
    public string DifficultyLevel { get; set; } = string.Empty;

    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
