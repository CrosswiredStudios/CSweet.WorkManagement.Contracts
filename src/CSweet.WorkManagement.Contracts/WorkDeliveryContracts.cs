using System.Text.Json;

namespace CSweet.WorkManagement.Contracts;

public static class WorkDeliveryCapabilities
{
    public const string Read = "work.delivery.read.v1";
    public const string Configure = "work.delivery.configure.v1";
    public const string Control = "work.delivery.control.v1";
    public const string Accept = "work.delivery.accept.v1";
    public const string Recover = "work.delivery.recover.v1";
    public const string Evidence = "work.delivery.evidence.read.v1";
    public const string Review = "work.delivery.review.complete.v1";
    public const string Correct = "work.delivery.correction.coordinate.v1";
    public const string Changed = "com.csweet.work-delivery.changed.v1";
    public static IReadOnlyList<string> All { get; } = [Read, Configure, Control, Accept, Recover, Evidence, Review, Correct];
}

public static class WorkExecutionScopes
{
    public const string Task = "Task";
    public const string Story = "Story";
    public const string Epic = "Epic";
    public const string Release = "Release";
    public const string Ticket = "Ticket";
}

/// <summary>One agent-authored step. Handler selects execution mechanics; Key and order are plan decisions.</summary>
public sealed record WorkDeliveryTicketStep(string Key, string Handler, WorkStageAssignment Assignment,
    string Instructions = "");
public sealed record WorkItemWorkflowDefinition(IReadOnlyList<WorkDeliveryTicketStep> Steps)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public WorkApprovedSource? ProjectCompletionSource { get; init; }
    public string Scope { get; init; } = WorkExecutionScopes.Ticket;
    public Guid? ScopeItemId { get; init; }
    public IReadOnlyList<Guid> EvidenceItemIds { get; init; } = [];
    public bool PromoteOnCompletion { get; init; }
    public IReadOnlyList<Guid> CompleteContainerItemIds { get; init; } = [];
    public IReadOnlyList<Guid> FinalReleaseDependencyItemIds { get; init; } = [];
}
/// <summary>A canonical ticket initiates work after its declared predecessors complete.</summary>
public sealed record WorkDeliveryTicketWorkflow(Guid TicketId, IReadOnlyList<WorkDeliveryTicketStep> Steps)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public WorkApprovedSource? ProjectCompletionSource { get; init; }
    public string Scope { get; init; } = WorkExecutionScopes.Ticket;
    public Guid? ScopeItemId { get; init; }
    public IReadOnlyList<Guid> EvidenceItemIds { get; init; } = [];
    public bool PromoteOnCompletion { get; init; }
    public IReadOnlyList<Guid> CompleteContainerItemIds { get; init; } = [];
    public IReadOnlyList<Guid> FinalReleaseDependencyItemIds { get; init; } = [];
    public WorkItemWorkflowDefinition Definition() => new(Steps) { ProjectCompletionSource=ProjectCompletionSource,Scope=Scope,ScopeItemId=ScopeItemId,EvidenceItemIds=EvidenceItemIds,
        PromoteOnCompletion=PromoteOnCompletion,CompleteContainerItemIds=CompleteContainerItemIds,FinalReleaseDependencyItemIds=FinalReleaseDependencyItemIds };
}
public sealed record WorkApprovedSource(Guid DocumentId, Guid RevisionId, string Digest);
public sealed record WorkstreamDeliveryCompletion(Guid PlanId, long ScopeRevision, WorkApprovedSource ApprovedSource);
public sealed record CompleteWorkstreamDeliveryRequest(Guid WorkstreamId,long ExpectedRevision,WorkstreamDeliveryCompletion Evidence,string IdempotencyKey);

/// <summary>Repository branches are owned by a delivery scope, never by a caller's workspace.</summary>
public sealed record WorkDeliveryBranchBinding(Guid RepositoryId, string Scope, Guid? ItemId,
    string SourceBranch, string TargetBranch)
{
    /// <summary>When declared, create the target branch from this existing branch before preparing the source.</summary>
    public string? TargetBaseBranch { get; init; }
    public WorkDeliveryBuildSpecification? Build { get; init; }
    /// <summary>certified-build (legacy default), repository-build or compute-test. Compute tests authorize a review link, never public deployment.</summary>
    public string ReadinessMode { get; init; } = "certified-build";
}
public sealed record WorkDeliveryBuildSpecification(Guid ToolchainDefinitionId, Guid ProviderInstallationId,
    string RecipeKey, string TargetKey, JsonElement Configuration);
public sealed record WorkDeliveryScopeAssignment(string Scope, Guid? ItemId,
    Guid BoardId, IReadOnlyList<WorkStageAssignment> Stages);
/// <summary>Proposed task staffing for draft validation only. Activation requires finalized, authorized task assignments.</summary>
public sealed record WorkDeliveryTaskAssignment(Guid ItemId, IReadOnlyList<WorkStageAssignment> Stages);
public sealed record WorkDeliveryScopeSnapshot(string Scope, Guid? ItemId, Guid BoardId,
    long PlanningRevision, IReadOnlyList<Guid> ChildIds, WorkItemPlanningSpecification Planning,
    IReadOnlyList<WorkStageAssignment> Stages)
{
    public IReadOnlyDictionary<Guid, long> ChildPlanningRevisions { get; init; } = new Dictionary<Guid, long>();
    public IReadOnlyDictionary<Guid, string> ChildDeliveryDigests { get; init; } = new Dictionary<Guid, string>();
    public WorkDeliveryTicketWorkflow? TicketWorkflow { get; init; }
    public IReadOnlyList<Guid> PredecessorItemIds { get; init; } = [];
    public long? TicketPlanningRevision { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkDeliveryTaskAssignment>? ChildAssignments { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkDeliveryOriginalInput>? ChildInputs { get; init; }
}
public sealed record ConfigureWorkDeliveryPlanRequest(Guid WorkstreamId, string Name,
    Guid ManagerOrganizationUserId, IReadOnlyList<Guid> EpicItemIds,
    IReadOnlyList<WorkDeliveryBranchBinding> Branches,
    IReadOnlyList<WorkDeliveryScopeAssignment> Assignments, string IdempotencyKey)
{
    public Guid? PlanId { get; init; }
    public long ExpectedRevision { get; init; }
    public WorkItemPlanningSpecification? ReleasePlanning { get; init; }
    public IReadOnlyList<WorkDeliveryTaskAssignment> TaskAssignments { get; init; } = [];
    public IReadOnlyList<WorkDeliveryTicketWorkflow> TicketWorkflows { get; init; } = [];
}
public sealed record ReadWorkDeliveryPlansRequest(Guid WorkstreamId, Guid? PlanId = null,
    int Limit = 50, Guid? AfterId = null);
public sealed record ControlWorkDeliveryPlanRequest(Guid PlanId, long ExpectedRevision,
    string Action, string IdempotencyKey, string? Reason = null)
{
    /// <summary>For return-review-criteria only. Preserve the unresolved obligations and re-review the retained document.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ReturnReviewCriteria? ReturnCriteria { get; init; }
    /// <summary>Exact manager-approved planning delta. Unlisted changes cannot be adopted by reconciliation.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkPlanningRevisionChange>? PlanningChanges { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkDeliveryTaskAssignment>? PreservedTaskAssignments { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkDeliveryOriginalInput>? PreservedInputs { get; init; }
}
public sealed record ReturnReviewCriteria(Guid ItemId, long ItemRevision, long PlanningRevision,
    Guid StageId, Guid AttemptId, IReadOnlyList<ReviewCriterionOwner> Owners);
/// <summary>Zero-based position in the pinned ticket. The linked open issue must already carry this exact check.</summary>
public sealed record ReviewCriterionOwner(int CriterionIndex, Guid IssueId, long IssueRevision);
public sealed record WorkPlanningRevisionChange(Guid ItemId, long FromRevision, long ToRevision);
public sealed record WorkDeliveryOriginalInput(Guid ItemId,string DeliverySpecificationJson,
    Guid? AccountableOrganizationUserId,IReadOnlyList<WorkStageAssignment> Stages);
public sealed record DecideWorkDeliveryAcceptanceRequest(Guid PlanId, Guid ExecutionId,
    long ExpectedRevision, string CandidateDigest, bool Approved, string Summary,
    IReadOnlyList<WorkDeliveryCriterionResult> Criteria, IReadOnlyList<string> Findings,
    string IdempotencyKey);
public sealed record RecoverWorkDeliveryRequest(Guid PlanId, Guid ExecutionId,
    long ExpectedRevision, string IdempotencyKey, string Reason)
{
    public IReadOnlyList<WorkDeliveryFindingResolution> Resolutions { get; init; } = [];
}
public sealed record WorkDeliveryFindingResolution(Guid FindingId, IReadOnlyList<Guid> RemediationTaskIds, string Evidence);
/// <summary>Durable manager-owned handoff, independent of incident prose and the original sprint.</summary>
public sealed record WorkDeliveryCorrection(Guid Id, Guid ExecutionId, string CandidateDigest, Guid BoardId,
    Guid OwnerOrganizationUserId, string Status, long Revision, IReadOnlyList<Guid> FindingIds,
    Guid? SourceItemId = null, Guid? FollowUpPlanId = null, IReadOnlyList<Guid>? RemediationTaskIds = null,
    string? WaitingReason = null)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<Guid>? SourceItemIds { get; init; }
}
/// <summary>Bind authorized follow-up work, or retain an explicit planning/staffing wait. Never accepts a model claim of completion.</summary>
public sealed record CoordinateWorkDeliveryCorrectionRequest(Guid PlanId, Guid CorrectionId, long ExpectedRevision,
    string IdempotencyKey, Guid? SourceItemId = null, Guid? FollowUpPlanId = null,
    IReadOnlyList<Guid>? RemediationTaskIds = null, string? WaitingReason = null)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<Guid>? SourceItemIds { get; init; }
}
public sealed record WorkDeliveryFindingResponse(Guid Id, Guid ExecutionId, string CandidateDigest, string Summary,
    string Status, IReadOnlyList<Guid> RemediationTaskIds, string? ResolutionEvidence);
public sealed record CompleteWorkDeliveryReviewRequest(Guid PlanId, Guid ExecutionId,
    Guid StageExecutionId, long ExpectedRevision, WorkDeliveryReviewResult Result, string IdempotencyKey);
public sealed record WorkDeliveryCriterionResult(string Criterion, bool Satisfied, string Evidence);
public sealed record WorkArtifactQualityResult(Guid ArtifactId, Guid RevisionId, string Sha256,
    bool Passed, string Summary, IReadOnlyList<WorkDeliveryCriterionResult> Criteria, IReadOnlyList<string> Findings);
public sealed record WorkDeliveryRepositoryCandidate(Guid RepositoryId, string SourceBranch,
    string TargetBranch, string SourceCommitSha, string TargetCommitSha,
    string CandidateCommitSha, Guid? BuildId = null);
public sealed record WorkDeliveryDocumentCandidate(Guid ItemId, Guid ArtifactId,
    Guid RevisionId, string Sha256);
public sealed record WorkDeliveryCandidate(string Digest, long ScopeRevision,
    IReadOnlyList<WorkDeliveryRepositoryCandidate> Repositories,
    IReadOnlyList<WorkDeliveryDocumentCandidate> Documents);
public sealed record WorkDeliveryReviewResult(string CandidateDigest, bool Approved, string Summary,
    IReadOnlyList<WorkDeliveryCriterionResult> Criteria, IReadOnlyList<string> Findings)
{
    public IReadOnlyList<WorkDeliveryValidationEvidence> Validations { get; init; } = [];
    public IReadOnlyList<Guid> BuildIds { get; init; } = [];
    public IReadOnlyList<WorkDeliveryComputeEvidence> ComputeTests { get; init; } = [];
}
public sealed record WorkDeliveryBuildPending(string CandidateDigest, IReadOnlyList<Guid> BuildIds);
/// <summary>Durable wake receipt. RetryAt bounds recovery of setup or authority waits without throwing away the candidate.</summary>
public sealed record WorkDeliveryComputePending(string CandidateDigest, IReadOnlyList<Guid> OperationIds, DateTimeOffset RetryAt);
public sealed record WorkDeliveryComputeEvidence(Guid RepositoryId, string CommitSha, string ArchiveSha256,
    Guid EnvironmentId, long Generation, Guid ValidationOperationId, Guid PublicationOperationId,
    string Url, DateTimeOffset UrlExpiresAt);
public sealed record WorkDeliveryValidationEvidence(Guid RepositoryId, string CommitSha, string Command,
    int ExitCode, bool Succeeded, string Output);
public sealed record ReadWorkDeliveryEvidenceRequest(Guid PlanId, Guid ExecutionId, Guid? RepositoryId = null)
{
    /// <summary>Byte offset of the requested archive page. Omit for the legacy complete response.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? ArchiveOffset { get; init; }
}
public sealed record WorkDeliveryDocumentContent(Guid ArtifactId, Guid RevisionId, string Sha256, string Content);
public sealed record WorkDeliveryEvidenceResponse(WorkDeliveryCandidate Candidate,
    IReadOnlyList<WorkDeliveryDocumentContent> Documents, byte[]? Archive = null,
    string? ArchiveSha256 = null, string? CommitSha = null)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? ArchiveOffset { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? ArchiveLength { get; init; }
    public IReadOnlyList<DeliveryBuildV2> Builds { get; init; } = [];
    public IReadOnlyList<WorkDeliveryChildEvidence> Children { get; init; } = [];
}
public sealed record WorkDeliveryChildEvidence(Guid ItemId, long PlanningRevision, string DeliveryKind,
    WorkExecutionOutcomeV1? TechnicalReview, WorkExecutionOutcomeV1? Quality, string? IntegratedCommitSha);
public sealed record WorkDeliveryPromotionReceipt(Guid RepositoryId, string SourceCommitSha,
    string TargetCommitSha, string Status, string? MergeCommitSha, string? Error);
public sealed record WorkDeliveryExecutionResponse(Guid Id, string Scope, Guid? ItemId,
    Guid BoardId, string Status, string CurrentStageKey, long Revision,
    WorkDeliveryCandidate? Candidate, string? BlockedReason,
    IReadOnlyList<WorkStageExecutionResponse> Stages,
    IReadOnlyList<WorkDeliveryPromotionReceipt> Promotions)
{
    public Guid? WorkflowTicketId { get; init; }
}
public sealed record WorkDeliveryPlanResponse(Guid Id, Guid WorkstreamId, string Name,
    Guid ManagerOrganizationUserId, string Status, long Revision, long ScopeRevision,
    IReadOnlyList<Guid> EpicItemIds, IReadOnlyList<WorkDeliveryBranchBinding> Branches,
    IReadOnlyList<WorkDeliveryScopeSnapshot> Scopes,
    IReadOnlyList<WorkDeliveryExecutionResponse> Executions,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt)
{
    public IReadOnlyList<WorkDeliveryFindingResponse> Findings { get; init; } = [];
    public IReadOnlyList<WorkDeliveryCorrection> Corrections { get; init; } = [];
}

/// <summary>One pre-integration measurement. Only the broker binds the current publication,
/// assignment and requesting attempt. The check is untrusted prose, never a command or a grant.</summary>
public sealed record ReviewVerification(Guid ReviewStageId, Guid ReviewAttemptId, Guid PublicationId,
    Guid RepositoryId, string SourceCommitSha, string TargetCommitSha, int CriterionNumber, string Reason, string Check)
{
    public const string Stage = "review-verification";
    public const string VerifierSkill = "review-verification-v1";
    public const string ReviewerSkill = "review-evidence-v1";
    public const string EvidenceKind = "review-measurement.v1";
    public const string HistoryKind = "review-history.v1";
    public const string SourceKind = "review-source.v1";
    public const string Measured = "measured";
}

public sealed record ReviewMeasurement(ReviewVerification Request, Guid VerifierAttemptId,
    WorkDeliveryReviewResult Observation, IReadOnlyList<WorkExecutionEvidence> Receipts);

/// <summary>A real sprint identity exists only for Task scope. Aggregate reviews use DeliveryExecutionId.</summary>
public sealed record WorkExecutionAssignment(Guid ExecutionId, Guid StageExecutionId,
    Guid AttemptId, Guid OrganizationId, Guid WorkstreamId, Guid BoardId, Guid? ItemId,
    string Scope, Guid? DeliveryPlanId, long ScopeRevision, Guid? SprintExecutionId,
    Guid? SprintId, long AssignmentRevision, string Identifier, Guid? PolicyRevisionId,
    string StageKey, int Traversal, int Attempt, DateTimeOffset Deadline,
    string Instructions, JsonElement Item, JsonElement Input,
    IReadOnlyList<WorkExecutionOutcomeV1> PriorOutcomes,
    IReadOnlyList<WorkExecutionEvidence> Evidence, WorkDeliveryCandidate? Candidate = null)
{
    public Guid OrganizationUserId { get; init; }
    public Guid? AgentInstallationId { get; init; }
    public long PlanningRevision { get; init; }
    public IReadOnlyList<string> PermittedOutcomes { get; init; } = [];
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public WorkResultContract? ResultContract { get; init; }
    public string? Handler { get; init; }
    public Guid? WorkflowTicketId { get; init; }
    public QaDeployment? QualityDeployment { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ReviewVerification? Verification { get; init; }
    /// <summary>Validate task authority without translating or dropping envelope fields.</summary>
    public WorkExecutionAssignment RequireTaskScope()
    {
        if (Scope != WorkExecutionScopes.Task || SprintExecutionId is not { } execution ||
            SprintId is not { } sprint || ItemId is not { } item || PolicyRevisionId is not { } policy)
            throw new InvalidOperationException("An aggregate assignment is not sprint work.");
        return this;
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public Guid TaskItemId => RequireTaskScope().ItemId!.Value;
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid TaskSprintId => RequireTaskScope().SprintId!.Value;
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid TaskSprintExecutionId => RequireTaskScope().SprintExecutionId!.Value;
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid TaskPolicyRevisionId => RequireTaskScope().PolicyRevisionId!.Value;
}
