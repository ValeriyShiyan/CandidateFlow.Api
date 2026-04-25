using CandidateFlow.Api.Models;

namespace CandidateFlow.Api.Dtos;

public sealed record CandidateCommentResponse(
    int Id,
    string Text,
    DateTime CreatedAtUtc);

public sealed record CandidateResponse(
    int Id,
    string FullName,
    string Email,
    string? Telegram,
    string? Vacancy,
    CandidateStage Stage,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    IReadOnlyList<CandidateCommentResponse> Comments);

public sealed record StageStatsResponse(CandidateStage Stage, int Count);

public sealed record CandidateStatsResponse(int Total, IReadOnlyList<StageStatsResponse> ByStage);
