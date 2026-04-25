using CandidateFlow.Api.Models;

namespace CandidateFlow.Api.Dtos;

public sealed record CreateCandidateRequest(
    string FullName,
    string Email,
    string? Telegram,
    string? Vacancy);

public sealed record MoveStageRequest(
    CandidateStage Stage,
    string? Comment);

public sealed record AddCommentRequest(string Text);
