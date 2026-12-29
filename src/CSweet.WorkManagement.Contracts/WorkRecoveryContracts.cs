namespace CSweet.WorkManagement.Contracts;

/// <summary>Public current-state recovery facts. They are evidence, not an execution grant.</summary>
public static class WorkRecoveryCapabilities { public const string Read = "work.recovery.read.v1"; }
public sealed record ReadWorkRecoveryRequest(Guid ItemId)
{
    /// <summary>For project work supply the exact stage. ItemId names its task or delivery execution.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Guid? StageExecutionId { get; init; }
}

/// <summary>Current observation of one logical operation. Identity survives lease replacement.
/// Only the owning service may act, after rechecking the source, budget and grants.</summary>
public sealed record WorkOperationFacts(Guid StageExecutionId, string OperationKey, string InputDigest,
    string State, Guid? ProviderOperationId, Guid? ReceiptId, int AttemptsUsed, int? MaximumAttempts,
    DateTimeOffset? RecheckAt)
{
    public const string Confirmed = "Confirmed";
    public const string InFlight = "InFlight";
    public const string Waiting = "Waiting";
    public const string Uncertain = "Uncertain";
    public const string Stopped = "Stopped";
    public const string Failed = "Failed";
    public const string Ready = "Ready";
}
public sealed record WorkRecoveryFacts(Guid ItemId, Guid OwnerEmployeeId, Guid? OwnerInstallationId,
    Guid? BoardId, string FailureCode, string? FailedCapability, string Eligibility, string Basis, string Explanation)
{
    public WorkOperationFacts? Operation { get; init; }
    public Guid? FailureEventId { get; init; }
    public string? ContinuationCapability { get; init; }
    public bool CanResume => Eligibility is "Permitted" or "AlternativeAvailable";
}

/// <summary>A wake hint. Recipients must reread current work and operation facts; this event grants no retry.</summary>
public static class WorkRecoveryEvents { public const string Changed = "work.recovery.changed.v1"; }
public sealed record WorkRecoveryChangedEvent(Guid OwnerEmployeeId);
