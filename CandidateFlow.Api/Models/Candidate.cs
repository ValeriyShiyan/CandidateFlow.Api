namespace CandidateFlow.Api.Models;

public sealed class Candidate
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Telegram { get; set; }

    public string? Vacancy { get; set; }

    public CandidateStage Stage { get; set; } = CandidateStage.Applied;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<CandidateComment> Comments { get; set; } = new();
}
