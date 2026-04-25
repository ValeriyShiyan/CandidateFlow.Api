using CandidateFlow.Api.Models;

namespace CandidateFlow.Api.Services;

public sealed class CandidateWorkflowService
{
    private static readonly IReadOnlyDictionary<CandidateStage, CandidateStage[]> AllowedTransitions =
        new Dictionary<CandidateStage, CandidateStage[]>
        {
            [CandidateStage.Applied] = new[] { CandidateStage.Screening, CandidateStage.Rejected },
            [CandidateStage.Screening] = new[] { CandidateStage.TestTask, CandidateStage.TechnicalInterview, CandidateStage.Rejected },
            [CandidateStage.TestTask] = new[] { CandidateStage.TechnicalInterview, CandidateStage.Rejected },
            [CandidateStage.TechnicalInterview] = new[] { CandidateStage.Offer, CandidateStage.Rejected },
            [CandidateStage.Offer] = Array.Empty<CandidateStage>(),
            [CandidateStage.Rejected] = Array.Empty<CandidateStage>()
        };

    public bool CanMove(CandidateStage from, CandidateStage to)
    {
        return AllowedTransitions.TryGetValue(from, out var nextStages) && nextStages.Contains(to);
    }

    public IReadOnlyCollection<CandidateStage> GetAvailableNextStages(CandidateStage current)
    {
        return AllowedTransitions.TryGetValue(current, out var nextStages)
            ? nextStages
            : Array.Empty<CandidateStage>();
    }
}
