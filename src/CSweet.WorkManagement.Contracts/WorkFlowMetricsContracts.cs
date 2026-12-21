namespace CSweet.WorkManagement.Contracts;

public static class WorkFlowMetricConditionCodes
{
    public const string InsufficientCompletedSprints = "insufficient-completed-sprints";
    public const string InsufficientAttributedStages = "insufficient-attributed-stages";
    public const string SparseHistoricalBaseline = "sparse-historical-baseline";
}

public sealed record ReadWorkFlowMetricsRequest(Guid BoardId)
{
    /// <summary>Include board-level planning observations. Older readers omit this flag.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool IncludePlanning { get; init; }
    public Guid? TeamId { get; init; }
    public Guid? WorkstreamId { get; init; }
    public DateTimeOffset? WindowStart { get; init; }
    public DateTimeOffset? WindowEnd { get; init; }
    public int CompletedSprintLimit { get; init; } = 6;
}

public sealed record WorkFlowTeamMetrics(
    int CompletedSprintCount,
    decimal AverageVelocity,
    decimal AverageCapacityUtilizationPercent,
    int CompletedItemCount,
    int CompletedStageCount,
    decimal ThroughputPerWeek,
    decimal MedianCycleTimeHours,
    decimal P85CycleTimeHours,
    int CurrentWorkInProgress,
    int PendingDemand,
    int BlockedCount,
    decimal BlockedDurationHours,
    int CarryoverItemCount,
    int ScopeChangeCount,
    int RetryCount,
    decimal ReworkRatePercent,
    decimal RemainingPoints,
    decimal AverageVelocityPoints,
    decimal ProjectedSprintCount,
    bool IsOverCapacity);

/// <summary>Per-principal work flow; deliberately not an individual point-velocity score.</summary>
public sealed record WorkFlowPrincipalMetrics(
    Guid OrganizationUserId,
    Guid? AgentInstallationId,
    string? RoleKey,
    int AssignedStageCount,
    int CompletedStageCount,
    decimal ThroughputPerWeek,
    decimal MedianCycleTimeHours,
    decimal P85CycleTimeHours,
    int CurrentWorkInProgress,
    int PendingDemand,
    int BlockedCount,
    decimal BlockedDurationHours,
    int RetryCount,
    decimal ReworkRatePercent,
    IReadOnlyList<string> ConditionCodes);

public sealed record WorkFlowMetricsReport(
    Guid BoardId,
    Guid? TeamId,
    Guid? WorkstreamId,
    DateTimeOffset WindowStart,
    DateTimeOffset WindowEnd,
    int CompletedSprintLimit,
    string SourceRevision,
    DateTimeOffset GeneratedAt,
    WorkFlowTeamMetrics Team,
    IReadOnlyList<WorkFlowPrincipalMetrics> Principals,
    IReadOnlyList<string> ConditionCodes)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public WorkPlanningEvidence? Planning { get; init; }
}

/// <summary>Optional boardIncrement summary in a board coordination request. These are agent
/// declarations, never approval, execution authority or a substitute for verified publication.</summary>
public sealed record WorkPlanningIncrement(string Key, string Title, bool? Provisional = null);

/// <summary>Optional advisory reply to a boardIncrement request. The sender copies the increment
/// key and the request's opaque revision. The requester must verify both before accepting the advice.</summary>
public sealed record WorkPlanningDeferral(string Key, string Revision, string Rationale, string RevisitWhen)
{
    public const string ArtifactType = "work.planning.deferral.v1";
}

/// <summary>Observed board facts. Eligibility, economic value and time to start are judgments for callers.</summary>
public sealed record WorkPlanningEvidence(
    int CompletedSprints, decimal? AverageDeliveredPoints, int CompletedItems, decimal? MedianItemSeconds,
    int RemainingItems, decimal RemainingEstimatedPoints, int UnestimatedItems,
    int QueuedWithoutOpenDependencies, int WaitingOnDependencies, int InProgress, int Blocked,
    int BusyAssignees, int ScopeChanges, int RevisitedItems, int ObservedExecutions,
    int ChangedProjectDecisions, int PendingProjectDecisions,
    WorkDraftHistory Drafts, WorkDraftHistory ProvisionalDrafts, bool SampleTruncated)
{
    /// <summary>Changes with observations, independent of report generation time and staffing revision.</summary>
    public string Revision { get; init; } = "";
}

/// <summary>Terminal board refinement sessions. Unpublished drafts can still be under consideration.
/// Cost and token totals include only measured calls attached to these sessions.</summary>
public sealed record WorkDraftHistory(
    int Returned, int Published, int EarlierUnpublished, int CancelledOrFailed,
    int DurationSamples, decimal? MedianSeconds, decimal? UpperQuartileSeconds,
    long Calls, long CallsWithTokens, long? ReportedTokens, long PricedCalls,
    decimal? EstimatedLowUsd, decimal? EstimatedHighUsd)
{
    /// <summary>Explicitly deferred requests are excluded from returns and durations. Their calls still count.</summary>
    public int Deferred { get; init; }
    /// <summary>Measured tokens on earlier unpublished returns only. This is not a claim that work was wasted.</summary>
    public long? EarlierUnpublishedTokens { get; init; }
}
