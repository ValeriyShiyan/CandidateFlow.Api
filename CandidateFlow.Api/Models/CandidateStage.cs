using System.Text.Json.Serialization;

namespace CandidateFlow.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CandidateStage
{
    Applied = 0,
    Screening = 1,
    TestTask = 2,
    TechnicalInterview = 3,
    Offer = 4,
    Rejected = 5
}