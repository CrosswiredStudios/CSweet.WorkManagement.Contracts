using System.Text.Json;
using CSweet.WorkManagement.Contracts;
using Xunit;

public class ReviewCriterionOwnerTests
{
    [Fact]
    public void Review_return_preserves_legacy_control_and_round_trips_exact_revisions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var control = new ControlWorkDeliveryPlanRequest(Guid.NewGuid(), 4, "pause", "receipt");
        Assert.False(JsonSerializer.SerializeToElement(control, options).TryGetProperty("returnCriteria", out _));
        var owner = new ReviewCriterionOwner(5, Guid.NewGuid(), 8);
        var move = new ReturnReviewCriteria(Guid.NewGuid(), 6, 2, Guid.NewGuid(), Guid.NewGuid(), [owner]);
        var wire = JsonSerializer.Serialize(control with { Action = "return-review-criteria", ReturnCriteria = move }, options);
        var restored = JsonSerializer.Deserialize<ControlWorkDeliveryPlanRequest>(wire, options)!.ReturnCriteria!;
        Assert.Equal(move with { Owners = restored.Owners }, restored);
        Assert.Equal(owner, Assert.Single(restored.Owners));
    }
}
