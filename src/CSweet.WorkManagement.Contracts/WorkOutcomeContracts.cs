namespace CSweet.WorkManagement.Contracts;

/// <summary>Read the current project, or inspect a retained revision. Resume only with the issued cursor.</summary>
public sealed record ReadWorkOutcomesRequest(Guid WorkstreamId, long? ApprovedRevision = null,
    long? CoverageRevision = null, string? Cursor = null, int PageSize = 25);

public sealed record WorkOutcomeBasis(long ApprovedRevision, long CoverageRevision, string Digest);

public sealed record WorkOutcomePage(Guid WorkstreamId, WorkOutcomeBasis Basis, Guid? SourceProposalId,
    IReadOnlyList<WorkRequiredOutcome> Outcomes, string? NextCursor, IReadOnlyList<string> IncompleteReasons,
    bool Historical, int Total)
{
    public bool IsComplete => !Historical && NextCursor is null && IncompleteReasons.Count == 0 && Total == Outcomes.Count;
}

public sealed record WorkRequiredOutcome(string Key, string Statement, string Origin, Guid? AccountableOwnerId,
    long IntroducedAt, long? RemovedAt, IReadOnlyList<string> Predecessors,
    WorkOutcomeCoverage? Coverage, long CoverageRevision, string Status, IReadOnlyList<string> Reasons,
    IReadOnlyList<WorkOutcomeEvidence> Evidence, WorkOutcomePolicy? Policy = null,
    Guid? PolicyOwnerId = null, Guid? ChangeProposalId = null, Guid? FindingId = null);

public sealed record WorkOutcomeEvidence(Guid StageId, Guid AttemptId, Guid ReviewerId, string CandidateDigest,
    string Criterion, DateTimeOffset ReviewedAt);

/// <summary>References are scoped by the authenticated organization and project. A link never approves the target.</summary>
public sealed record WorkOutcomeCoverage(string Key, string Rationale, WorkApprovedSource? Source = null,
    Guid[]? WorkItemIds = null, Guid[]? FindingIds = null, Guid[]? IssueIds = null,
    Guid[]? ProposalSessionIds = null, WorkOutcomeProof[]? Proofs = null,
    WorkOutcomeDecision? Decision = null);

public sealed record WorkOutcomeProof(Guid ExecutionId, Guid StageId, Guid AttemptId, string CandidateDigest);

public sealed record WorkOutcomeDecision(Guid DecisionId, long Revision);

/// <summary>Decision TypeData. The authority, type, selected option, key and approved basis must all match.</summary>
public sealed record WorkOutcomePolicy(string Key, string BasisDigest, string OptionId, string Rule,
    int? Quorum = null, int? MaximumAgeHours = null, string[]? Successors = null, Guid[]? RequiredStageIds = null)
{
    public const string DecisionType = "work.outcome.policy.v1";
    public const string Authority = "work.outcome.policy";
    public const string All = "all";
    public const string Any = "any";
    public const string AtLeast = "quorum";
    public const string Waive = "waive";
    public const string Withdraw = "withdraw";
    public const string Replace = "replace";
}

public sealed record ReconcileWorkOutcomesRequest(Guid WorkstreamId, WorkOutcomeBasis Expected,
    IReadOnlyList<WorkOutcomeCoverage> Changes, string IdempotencyKey);

public sealed record WorkOutcomeReceipt(Guid WorkstreamId, WorkOutcomeBasis Basis, bool Applied,
    IReadOnlyList<string> ChangedKeys, string? Conflict = null);
