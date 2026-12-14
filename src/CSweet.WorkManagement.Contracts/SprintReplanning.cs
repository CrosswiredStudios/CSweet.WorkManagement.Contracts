namespace CSweet.WorkManagement.Contracts;

/// <summary>Additional scheduling dependency. Both revisions are observed board item revisions.</summary>
public sealed record SprintInput(Guid ConsumerId, long ConsumerRevision, Guid SourceId, long SourceRevision);

/// <summary>
/// Admit ready prerequisite tickets and wait on the current blocked attempt. Existing accepted
/// scope and assignment history are retained. A capacity change requires separate authority.
/// </summary>
public sealed record ReplanWorkSprintRequest(
    Guid BoardId, Guid SprintId, Guid ExecutionId, long ExpectedExecutionRevision, long ExpectedSprintRevision,
    Guid BlockedItemId, Guid ExpectedAttemptId, IReadOnlyList<SprintInput> Inputs, string IdempotencyKey,
    decimal? RevisedCapacityPoints = null, string? PreviousCapacityKey = null);
