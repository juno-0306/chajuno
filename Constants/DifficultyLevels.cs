namespace MicroLearnEnglishLMS.Constants;

public static class DifficultyLevels
{
    public const string Easy = "Easy";
    public const string Medium = "Medium";
    public const string Hard = "Hard";

    public static readonly string[] All = [Easy, Medium, Hard];

    public static string FromScore(int scorePercent)
    {
        if (scorePercent < 50)
            return Easy;
        if (scorePercent <= 80)
            return Medium;
        return Hard;
    }
}
