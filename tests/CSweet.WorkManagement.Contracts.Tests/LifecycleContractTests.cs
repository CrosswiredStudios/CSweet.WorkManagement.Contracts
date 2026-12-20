using System.Text.Json;
using Xunit;

namespace CSweet.WorkManagement.Contracts.Tests;

public sealed class LifecycleContractTests
{
    [Fact]
    public void Earlier_gate_responses_do_not_claim_initial_evidence_and_commands_preserve_proof()
    {
        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        Assert.False(JsonSerializer.Deserialize<WorkstreamGateSummary>("{}", web)!.HasInitialSubmission);
        var request = new AdvanceWorkstreamLifecycleRequest(Guid.NewGuid(), 17, "profile", "a", "b", Guid.NewGuid(), 3, "advance")
        {
            EvaluatedBuild = new(Guid.NewGuid(), 2, Guid.NewGuid(), "sha", Guid.NewGuid(), 4)
        };
        Assert.Equal(request, JsonSerializer.SerializeToElement(request, web).Deserialize<AdvanceWorkstreamLifecycleRequest>(web));
    }
}
