using System.ComponentModel.DataAnnotations;

namespace MicroLearnEnglishLMS.Models;

public class Question
{
    public int Id { get; set; }
    public int QuizId { get; set; }

    [Required]
    [StringLength(500)]
    public string QuestionText { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    [Display(Name = "Option A")]
    public string OptionA { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    [Display(Name = "Option B")]
    public string OptionB { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    [Display(Name = "Option C")]
    public string OptionC { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    [Display(Name = "Option D")]
    public string OptionD { get; set; } = string.Empty;

    /// <summary>Correct choice: A, B, C, or D.</summary>
    [Required]
    [StringLength(1)]
    [Display(Name = "Correct Answer")]
    public string CorrectAnswer { get; set; } = string.Empty;

    public Quiz Quiz { get; set; } = null!;

    public string GetOptionText(string choice) => choice.ToUpperInvariant() switch
    {
        "A" => OptionA,
        "B" => OptionB,
        "C" => OptionC,
        "D" => OptionD,
        _ => string.Empty
    };
}
