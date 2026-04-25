using CandidateFlow.Api.Models;

namespace CandidateFlow.Api.Data;

public static class DbSeeder
{
    public static void Seed(CandidateFlowDbContext db)
    {
        if (db.Candidates.Any())
        {
            return;
        }

        var candidates = new[]
        {
            new Candidate
            {
                FullName = "Иван Петров",
                Email = "ivan.petrov@example.com",
                Telegram = "@ivan_petrov",
                Vacancy = ".NET Developer Intern",
                Stage = CandidateStage.Screening,
                Comments = new List<CandidateComment>
                {
                    new CandidateComment { Text = "Кандидат откликнулся на стажировку." }
                }
            },
            new Candidate
            {
                FullName = "Анна Смирнова",
                Email = "anna.smirnova@example.com",
                Telegram = "@anna_smirnova",
                Vacancy = ".NET Developer Intern",
                Stage = CandidateStage.TestTask,
                Comments = new List<CandidateComment>
                {
                    new CandidateComment { Text = "Отправлено тестовое задание." }
                }
            }
        };

        db.Candidates.AddRange(candidates);
        db.SaveChanges();
    }
}
