namespace CSweet.WorkManagement.Contracts;

/// <summary>A single manager-authorized transaction. Operations are ordered so surviving dependencies are revised before retirement.</summary>
public sealed record ApplyPlanningChangeSet(Guid WorkstreamId, IReadOnlyList<ReviseWorkItemPlanningRequest> Revisions,
    IReadOnlyList<TransitionWorkItemRequest> Retirements, string IdempotencyKey);

public sealed record PlanningChangeSetResult(Guid WorkstreamId, IReadOnlyList<Guid> RevisedItemIds, IReadOnlyList<Guid> RetiredItemIds);
