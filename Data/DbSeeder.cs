using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Models;
using MicroLearnEnglishLMS.Services;

namespace MicroLearnEnglishLMS.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Users.Any(u => u.Username == "admin"))
        {
            db.Users.Add(new User
            {
                Username = "admin",
                Password = PasswordHasher.Hash("admin123"),
                Role = Roles.Admin
            });
            db.SaveChanges();
        }

        if (db.Lessons.Any())
            return;

        var lessons = new[]
        {
            new Lesson { Title = "Basic Greetings", Content = "Learn hello, goodbye, please, and thank you in everyday English conversations.", DifficultyLevel = DifficultyLevels.Easy },
            new Lesson { Title = "Simple Present Tense", Content = "Use the simple present to talk about habits, facts, and routines.", DifficultyLevel = DifficultyLevels.Easy },
            new Lesson { Title = "Describing Daily Routines", Content = "Practice vocabulary and sentences for morning, work, and evening activities.", DifficultyLevel = DifficultyLevels.Medium },
            new Lesson { Title = "Past Tense Stories", Content = "Tell short stories about past events using regular and irregular verbs.", DifficultyLevel = DifficultyLevels.Medium },
            new Lesson { Title = "Opinion Essays", Content = "Structure arguments with introductions, supporting points, and conclusions.", DifficultyLevel = DifficultyLevels.Hard },
            new Lesson { Title = "Advanced Idioms", Content = "Understand and use common idioms in professional and academic settings.", DifficultyLevel = DifficultyLevels.Hard }
        };

        db.Lessons.AddRange(lessons);
        db.SaveChanges();

        foreach (var lesson in lessons)
        {
            var quiz = new Quiz { LessonId = lesson.Id };
            db.Quizzes.Add(quiz);
            db.SaveChanges();

            db.Questions.AddRange(
                new Question
                {
                    QuizId = quiz.Id,
                    QuestionText = $"What is the main focus of \"{lesson.Title}\"?",
                    OptionA = "Grammar only",
                    OptionB = "The lesson topic described in the content",
                    OptionC = "Unrelated vocabulary",
                    OptionD = "Pronunciation drills only",
                    CorrectAnswer = "B"
                },
                new Question
                {
                    QuizId = quiz.Id,
                    QuestionText = $"Which difficulty level is \"{lesson.Title}\"?",
                    OptionA = DifficultyLevels.Easy,
                    OptionB = DifficultyLevels.Medium,
                    OptionC = DifficultyLevels.Hard,
                    OptionD = "Unknown",
                    CorrectAnswer = lesson.DifficultyLevel switch
                    {
                        DifficultyLevels.Easy => "A",
                        DifficultyLevels.Medium => "B",
                        _ => "C"
                    }
                },
                new Question
                {
                    QuizId = quiz.Id,
                    QuestionText = "How should you apply this lesson?",
                    OptionA = "Memorize without practice",
                    OptionB = "Practice regularly in context",
                    OptionC = "Skip review entirely",
                    OptionD = "Ignore examples",
                    CorrectAnswer = "B"
                });
            db.SaveChanges();
        }
    }
}
