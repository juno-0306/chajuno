namespace MicroLearnEnglishLMS.Models;

public class Result
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int QuizId { get; set; }
    public int Score { get; set; }

    public User User { get; set; } = null!;
    public Quiz Quiz { get; set; } = null!;
}
