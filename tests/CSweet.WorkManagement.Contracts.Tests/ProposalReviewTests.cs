using System.Text.Json;

namespace CSweet.WorkManagement.Contracts.Tests;

public sealed class ProposalReviewTests
{
    private static readonly JsonSerializerOptions Wire = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Existing_reconciliations_omit_proposal_fields()
    {
        var project = Guid.NewGuid();
        WorkOutcomeBasis expected = new(3, 2, "basis");
        var request = new ReconcileWorkOutcomesRequest(project, expected, [new("one","report")], "change");
        var receipt = new WorkOutcomeReceipt(project, expected, true, ["one"]);
        Assert.Equal(JsonSerializer.Serialize(new { request.WorkstreamId, request.Expected, request.Changes, request.IdempotencyKey },Wire),
            JsonSerializer.Serialize(request, Wire));
        Assert.Equal(JsonSerializer.Serialize(new { receipt.WorkstreamId, receipt.Basis, receipt.Applied, receipt.ChangedKeys, receipt.Conflict },Wire),
            JsonSerializer.Serialize(receipt, Wire));
    }

    [Fact]
    public void Reviewed_result_keeps_provisional_refs_and_review_requirement()
    {
        var request = new ReconcileWorkOutcomesRequest(Guid.NewGuid(), new(3, 2, "basis"), [], "review")
        {
            Proposal = new(Guid.NewGuid(), Guid.NewGuid(), "proposal",
                [new("first","first-digest",true),new("next","next-digest",true)],
                [new("a","Publish the first source",["source"],["first","next"],true)])
        };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(request,Wire);
        var read = JsonSerializer.Deserialize<ReconcileWorkOutcomesRequest>(bytes,Wire)!;
        Assert.Empty(read.Changes);
        var result = Assert.Single(read.Proposal!.Results);
        Assert.True(result.SeparateReview);
        Assert.Equal(read.Proposal.Items.Select(item => item.Key), result.ProposalItemKeys);
        Assert.Equal(bytes, JsonSerializer.SerializeToUtf8Bytes(read,Wire));
    }
}
