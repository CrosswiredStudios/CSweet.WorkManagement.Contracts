using System.Text.Json;
using CSweet.WorkManagement.Contracts;
using Xunit;

public sealed class ExecutionOutcomeCompatibilityTests
{
    [Fact]
    public void Independent_author_can_report_an_unpublished_draft_without_magic_words()
    {
        var wire = """
            {"stageExecutionId":"de5192a0-4c1b-4173-90e6-2a9bda242f0b","attemptId":"49f55dab-6ba0-4631-b066-65b7e0bd5a75",
             "disposition":"Blocked","outcomeCode":"blocked","summary":"La propuesta quedó vacía.",
             "diagnostics":["draft-correction-required:v1"],"output":{},"evidence":[]}
            """;
        var valid = JsonSerializer.Deserialize<WorkExecutionOutcomeV1>(wire, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.True(WorkExecutionDiagnostics.IsDraftCorrection(valid, valid.StageExecutionId));
        Assert.False(WorkExecutionDiagnostics.IsDraftCorrection(valid, Guid.NewGuid()));
        foreach (var invalid in new[] {
            valid with { AttemptId = Guid.Empty }, valid with { Diagnostics = [] },
            valid with { Diagnostics = [.. valid.Diagnostics, WorkExecutionDiagnostics.DecisionRequired] },
            valid with { Diagnostics = ["draft-correction-required:v2"] },
            valid with { Evidence = [new("artifact", "report", "value")] },
            valid with { Output = JsonSerializer.SerializeToElement(new { submitted = true }) },
            valid with { OutcomeCode = "passed" }, valid with { Disposition = "Completed" }
        }) Assert.False(WorkExecutionDiagnostics.IsDraftCorrection(invalid, valid.StageExecutionId));
    }

    [Fact]
    public void OldInputHasNoInventedOutcomeAndNewInputRoundTrips()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var old = JsonSerializer.Deserialize<WorkExecutionInputV1>("{\"planningRevision\":1}", options)!;
        Assert.Empty(old.AllowedOutcomeCodes);
        var current = old with { AllowedOutcomeCodes = ["code-published", "completed"] };
        var copy = JsonSerializer.Deserialize<WorkExecutionInputV1>(JsonSerializer.Serialize(current, options), options)!;
        Assert.Equal(current.AllowedOutcomeCodes, copy.AllowedOutcomeCodes);
    }
}
