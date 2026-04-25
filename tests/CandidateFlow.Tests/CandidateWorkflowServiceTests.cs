using CandidateFlow.Api.Models;
using CandidateFlow.Api.Services;
using Xunit;

namespace CandidateFlow.Tests;

public sealed class CandidateWorkflowServiceTests
{
    private readonly CandidateWorkflowService _workflow = new();

    [Theory]
    [InlineData(CandidateStage.Applied, CandidateStage.Screening)]
    [InlineData(CandidateStage.Screening, CandidateStage.TestTask)]
    [InlineData(CandidateStage.Screening, CandidateStage.TechnicalInterview)]
    [InlineData(CandidateStage.TestTask, CandidateStage.TechnicalInterview)]
    [InlineData(CandidateStage.TechnicalInterview, CandidateStage.Offer)]
    public void CanMove_ReturnsTrue_ForAllowedTransitions(CandidateStage from, CandidateStage to)
    {
        var result = _workflow.CanMove(from, to);

        Assert.True(result);
    }

    [Theory]
    [InlineData(CandidateStage.Applied, CandidateStage.Offer)]
    [InlineData(CandidateStage.TestTask, CandidateStage.Offer)]
    [InlineData(CandidateStage.Rejected, CandidateStage.Screening)]
    [InlineData(CandidateStage.Offer, CandidateStage.Rejected)]
    public void CanMove_ReturnsFalse_ForForbiddenTransitions(CandidateStage from, CandidateStage to)
    {
        var result = _workflow.CanMove(from, to);

        Assert.False(result);
    }
}
