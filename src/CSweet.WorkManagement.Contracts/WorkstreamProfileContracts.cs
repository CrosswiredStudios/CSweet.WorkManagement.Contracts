using System.Text.Json;

namespace CSweet.WorkManagement.Contracts;

/// <summary>Generic project and portfolio capabilities owned by C-Sweet Core.</summary>
public static class WorkstreamCapabilityNames
{
    public const string ReadV1 = "platform.workstream.read.v1";
    public const string PlanProposeV2 = "platform.workstream.plan.propose.v2";
    public const string ChangeProposeV1 = "platform.workstream.change.propose.v1";
    public const string ReadOutcomesV1 = "platform.workstream.outcomes.read.v1";
    public const string ReconcileOutcomesV1 = "platform.workstream.outcomes.reconcile.v1";
    public const string CompleteDeliveryV1 = "platform.workstream.delivery.complete.v1";
    public const string AdvanceLifecycleV1 = "platform.workstream.lifecycle.advance.v1";
    public const string GateReadV1 = "platform.workstream.gate.read.v1";
    public const string GateSubmitV1 = "platform.workstream.gate.submit.v1";
    public const string GateDecideV1 = "platform.workstream.gate.decide.v1";
    public const string PortfolioReadV1 = "platform.management.portfolio.read.v1";
    public const string TeamRosterReadV2 = "platform.team-roster.read.v2";
}

public static class DecisionCapabilityNames
{
    public const string RequestV1 = "platform.decision.request.v1";
    public const string ReadV1 = "platform.decision.read.v1";
    public const string DecideV1 = "platform.decision.decide.v1";
}

public static class DeliveryEvidenceCapabilityNames
{
    public const string ToolchainCatalogReadV2 = "platform.toolchain.catalog.read.v2";
    public const string BuildRequestV2 = "platform.build.request.v2";
    public const string BuildReadV2 = "platform.build.read.v2";
    public const string BuildClaimV1 = "platform.build.claim.v1";
    public const string BuildHeartbeatV1 = "platform.build.heartbeat.v1";
    public const string BuildReportV2 = "platform.build.report.v2";
    public const string BuildCancelV1 = "platform.build.cancel.v1";
    public const string ValidationReadV2 = "platform.validation.read.v2";
    public const string PreviewCreateV2 = "platform.preview.create.v2";
    public const string PreviewReadV2 = "platform.preview.read.v2";
    public const string EvaluationPlanV1 = "platform.evaluation-session.plan.v1";
    public const string EvaluationReadV1 = "platform.evaluation-session.read.v1";
    public const string EvaluationReportV1 = "platform.evaluation-session.report.v1";
    public const string ReleaseReadinessReadV1 = "platform.release-readiness.read.v1";
    public const string ReleaseReadinessSubmitV1 = "platform.release-readiness.submit.v1";
    public const string PublicationProposeV1 = "platform.publication.propose.v1";
}

public static class MediaCapabilityNames
{
    public const string ProviderCatalogReadV1 = "platform.media-provider.catalog.read.v1";
    public const string JobRequestV1 = "platform.media-job.request.v1";
    public const string JobReadV1 = "platform.media-job.read.v1";
    public const string JobCancelV1 = "platform.media-job.cancel.v1";
    public const string AssetReferenceV1 = "platform.media-asset.reference.v1";
}

/// <summary>Generic event names. Domain meaning is carried by profile and type keys.</summary>
public static class WorkstreamEventNames
{
    public const string ChangedV2 = "com.csweet.workstream.changed.v2";
    public const string TeamAssignmentChangedV1 = "com.csweet.workstream.team-assignment.changed.v1";
    public const string SupervisionChangedV1 = "com.csweet.workstream.supervision.changed.v1";
    public const string AuthorityEnvelopeChangedV1 = "com.csweet.workstream.authority-envelope.changed.v1";
    public const string GateRequestedV1 = "com.csweet.workstream.gate.requested.v1";
    public const string GateDecidedV1 = "com.csweet.workstream.gate.decided.v1";
    public const string DecisionRequestedV1 = "com.csweet.decision.requested.v1";
    public const string DecisionDecidedV1 = "com.csweet.decision.decided.v1";
    public const string DecisionWithdrawnV1 = "com.csweet.decision.withdrawn.v1";
    public const string ArtifactRevisionSubmittedV1 = "com.csweet.artifact.revision.submitted.v1";
    public const string ArtifactRevisionDecidedV1 = "com.csweet.artifact.revision.decided.v1";
    public const string ArtifactPackageSubmittedV1 = "com.csweet.artifact.package.submitted.v1";
    public const string ArtifactPackageDecidedV1 = "com.csweet.artifact.package.decided.v1";
    public const string WorkItemChangedV1 = "com.csweet.work.item.changed.v1";
    public const string SprintChangedV1 = "com.csweet.work.sprint.changed.v1";
    public const string ExecutionChangedV1 = "com.csweet.work.execution.changed.v1";
    public const string BuildRequestedV1 = "com.csweet.build.requested.v1";
    public const string BuildPublishedV1 = "com.csweet.build.published.v1";
    public const string ValidationCompletedV1 = "com.csweet.validation.completed.v1";
    public const string EvaluationCompletedV1 = "com.csweet.evaluation-session.completed.v1";
    public const string MediaJobCompletedV1 = "com.csweet.media-job.completed.v1";
    public const string ReleaseReadinessChangedV1 = "com.csweet.release-readiness.changed.v1";
}

public static class WorkstreamProfileStatuses
{
    public const string Active = "Active";
    public const string Deprecated = "Deprecated";
    public const string Disabled = "Disabled";
}

/// <summary>An immutable, declarative specialization of the generic Workstream resource.</summary>
public sealed record WorkstreamProfileDefinition(
    string Key,
    int Version,
    string DisplayName,
    string MetadataSchemaJson,
    string LifecyclePolicyKey,
    string DefaultBoardProfileKey,
    string? AuthorityPolicyKey,
    string Status,
    string ProviderPackageId,
    string ProviderPackageVersion,
    string DefinitionDigest)
{
    public WorkBoardWorkflowTemplate? BoardWorkflow { get; init; }
    public WorkOrchestrationProfileTemplate? Orchestration { get; init; }
    public WorkAssignmentPolicyTemplate? AssignmentPolicy { get; init; }
}

/// <summary>A profile-contributed, domain-neutral board workflow.</summary>
public sealed record WorkBoardWorkflowTemplate(
    IReadOnlyList<WorkBoardWorkflowColumnTemplate> Columns);

public sealed record WorkBoardWorkflowColumnTemplate(
    string Key,
    string Name,
    string Category,
    string WipPolicy,
    int? WipLimit = null);

/// <summary>A profile-contributed orchestration graph with opaque domain keys.</summary>
public sealed record WorkOrchestrationProfileTemplate(
    string Name,
    string InitialStageKey,
    string MergeMode,
    WorkOrchestrationConcurrencyLimits Concurrency,
    IReadOnlyList<WorkOrchestrationProfileStageTemplate> Stages,
    IReadOnlyList<WorkOrchestrationTransitionDefinition> Transitions);

public sealed record WorkOrchestrationProfileStageTemplate(
    string Key,
    string Name,
    string StageType,
    string? ColumnKey,
    string Instructions,
    string InputSchemaJson,
    string OutputSchemaJson,
    int TimeoutSeconds,
    int? ConcurrencyLimit,
    WorkOrchestrationRetryPolicy RetryPolicy,
    string? PlatformAction = null,
    bool IsSuccessfulTerminal = false);

/// <summary>
/// Profile-contributed assignment guardrails. Role, specialization, capability, lifecycle, and
/// work-type keys are opaque to Core; only their generic relationships are interpreted.
/// </summary>
public sealed record WorkAssignmentPolicyTemplate(
    bool ExactRoleRequired,
    string SkillMatchMode,
    IReadOnlyList<WorkRoleAssignmentTemplate> Roles,
    IReadOnlyList<WorkPlanningQuorumTemplate> PlanningQuorums);

public sealed record WorkRoleAssignmentTemplate(
    string RoleKey,
    IReadOnlyList<string> EligibleWorkItemTypeKeys,
    IReadOnlyList<string> DefaultRelevantSpecializationKeys,
    IReadOnlyList<string> RequiredCapabilityKeys);

public sealed record WorkPlanningQuorumTemplate(
    string Key,
    IReadOnlyList<string> LifecycleStageKeys,
    IReadOnlyList<string> RequiredRoleKeys,
    bool IncludeAssignedRoles = false);

public static class WorkSkillMatchModes
{
    public const string RequiredThenPreferred = "RequiredThenPreferred";
    public const string PreferredOnly = "PreferredOnly";

    public static IReadOnlySet<string> All { get; } = new HashSet<string>(
        [RequiredThenPreferred, PreferredOnly], StringComparer.Ordinal);
}

public sealed record WorkstreamProfileReference(string Key, int Version, string DefinitionDigest);

public sealed record WorkstreamProfileContribution(
    string Key,
    int Version,
    string DefinitionResource);

public sealed record WorkstreamProfileManifest(
    IReadOnlyList<WorkstreamProfileContribution> Provides,
    IReadOnlyList<string> Requires);

/// <summary>Broker-authenticated resource context. Callers cannot broaden this context.</summary>
public sealed record AgentWorkContext(
    Guid OrganizationId,
    Guid WorkstreamId,
    Guid? TeamId,
    Guid? BoardId,
    Guid? WorkItemId,
    Guid? MilestoneId,
    Guid? GateId,
    Guid CorrelationId,
    Guid? CausationId,
    string? ProfileKey);

public sealed record WorkstreamAuthorityEnvelope(
    decimal? MaximumBudgetVariance,
    int? MaximumScheduleVarianceDays,
    IReadOnlyList<string> AuthorizedStaffingRoleKeys,
    IReadOnlyList<string> HumanRequiredActionKeys,
    IReadOnlyList<string> AgentAuthorizedActionKeys,
    DateTimeOffset? ExpiresAt);

public sealed record WorkstreamMilestoneProposal(
    string Key,
    string Name,
    string LifecycleStage,
    DateTimeOffset? TargetDate,
    IReadOnlyList<string> RequiredEvidenceTypeKeys,
    IReadOnlyList<string> RequiredReviewerRoleKeys);

public sealed record WorkstreamSupervisorProposal(
    Guid SupervisorOrganizationUserId,
    string RoleKey);

public sealed record WorkstreamPlanProposalV2Request(
    string Name,
    string Outcome,
    IReadOnlyList<string> SuccessCriteria,
    string LifecycleStage,
    Guid AccountableManagerOrganizationUserId,
    Guid? InitialTeamId,
    IReadOnlyList<WorkstreamSupervisorProposal> InitialSupervisors,
    IReadOnlyList<string> RequiredCapabilities,
    Guid? StrategicObjectiveId,
    DateTimeOffset? TargetDate,
    decimal? ProposedBudgetAmount,
    string? ProposedBudgetCurrency,
    string Rationale,
    string IdempotencyKey,
    string ProfileKey,
    int ProfileVersion,
    JsonElement ProfileData,
    WorkstreamAuthorityEnvelope AuthorityEnvelope,
    IReadOnlyList<WorkstreamMilestoneProposal> InitialMilestones,
    IReadOnlyList<EvidenceReference> InitialEvidence)
{
    /// <summary>Adopts an imported Proposed project through the same governed approval path.</summary>
    public Guid? ExistingProjectId { get; init; }
    public long? ExpectedProjectRevision { get; init; }
}

public sealed record ReadWorkstreamRequest(Guid WorkstreamId);

public sealed record WorkstreamDetail(
    Guid Id,
    string Name,
    string Outcome,
    IReadOnlyList<string> SuccessCriteria,
    string LifecycleStage,
    string Status,
    Guid AccountableManagerOrganizationUserId,
    DateTimeOffset? TargetDate,
    decimal? BudgetAmount,
    string? BudgetCurrency,
    string? ProfileKey,
    int? ProfileVersion,
    JsonElement? ProfileData,
    string? ProfileDefinitionDigest,
    long Revision,
    IReadOnlyList<WorkstreamStaffingRequirement>? StaffingRequirements = null)
{
    /// <summary>The assignment policy from the exact pinned profile revision.</summary>
    public WorkAssignmentPolicyTemplate? AssignmentPolicy { get; init; }
}

/// <summary>
/// A profile-declared staffing slot after Core has evaluated any bounded metadata predicate.
/// Core interprets only the generic predicate language and does not know the domain role key.
/// </summary>
public sealed record WorkstreamStaffingRequirement(
    string RoleKey,
    bool IsConditional,
    bool IsActive,
    string? BlockingDecisionTypeKey);

public sealed record WorkstreamChangeProposalRequest(
    Guid WorkstreamId,
    long ExpectedRevision,
    string Summary,
    JsonElement Changes,
    string Rationale,
    string IdempotencyKey);

/// <summary>Record one verified phase transition. Does not decide a gate or change the approved scope.</summary>
public sealed record AdvanceWorkstreamLifecycleRequest(
    Guid WorkstreamId,
    long ExpectedRevision,
    string ProfileDefinitionDigest,
    string FromStage,
    string ToStage,
    Guid GateId,
    long ExpectedGateRevision,
    string IdempotencyKey)
{
    public EvaluatedBuildMilestone? EvaluatedBuild { get; init; }
}

/// <summary>Exact evidence for entering a build evaluation phase before its formal exit review.</summary>
public sealed record EvaluatedBuildMilestone(
    Guid PackageId, int PackageVersion, Guid BuildId, string SourceRevision,
    Guid EvaluationId, long EvaluationRevision);

public sealed record WorkstreamTeamAssignment(
    Guid Id,
    Guid WorkstreamId,
    Guid TeamId,
    DateTimeOffset StartsAt,
    DateTimeOffset? EndsAt,
    long Revision);

public sealed record PortfolioSupervisionAssignment(
    Guid Id,
    Guid WorkstreamId,
    Guid SupervisorOrganizationUserId,
    string RoleKey,
    DateTimeOffset StartsAt,
    DateTimeOffset? EndsAt,
    long Revision);

public sealed record ReadPortfolioRequest(
    IReadOnlyList<Guid>? WorkstreamIds = null,
    bool IncludeClosed = false);

public sealed record PortfolioWorkstream(
    WorkstreamDetail Workstream,
    WorkstreamTeamAssignment? ActiveTeam,
    IReadOnlyList<WorkstreamGateSummary> Gates,
    IReadOnlyList<string> OpenDecisionSummaries);

public sealed record PortfolioResponse(IReadOnlyList<PortfolioWorkstream> Workstreams);

public static class WorkstreamGateStatuses
{
    public const string NotApplicable = "NotApplicable";
    public const string Pending = "Pending";
    public const string Submitted = "Submitted";
    public const string Approved = "Approved";
    public const string ChangesRequired = "ChangesRequired";
    public const string Rejected = "Rejected";
}

public sealed record EvidenceReference(
    string Kind,
    Guid ResourceId,
    Guid? RevisionId,
    string? Digest,
    string TypeKey,
    string Status);

public sealed record WorkstreamGateSummary(
    Guid Id,
    Guid WorkstreamId,
    string Key,
    string Name,
    string LifecycleStage,
    string Status,
    long Revision,
    DateTimeOffset? DueAt)
{
    /// <summary>Untouched evidence submitted with the approved project. This is not a gate decision.</summary>
    public bool HasInitialSubmission { get; init; }
    public bool SupportsReview { get; init; }
    public WorkstreamGateReview? Review { get; init; }
}

public static class WorkstreamGatePolicy
{
    public const string Managed = "gate-review";
    public static string Decide(string key) => $"gate:{key}:decide";
    public static string Build(string typeKey) => $"gate-build:{typeKey}";
}

/// <summary>Requested in a separate owner-approved change for projects predating managed reviews.</summary>
public sealed record WorkstreamGatePlan(IReadOnlyList<string> SelectedKeys, string BuildTypeKey);

public sealed record GateEvidence(EvidenceReference Reference, string Summary);

/// <summary>Current project facts for the accountable manager. The server rechecks them on mutation.</summary>
public sealed record WorkstreamGateReview(
    IReadOnlyList<string> RequiredTypes, IReadOnlyList<string> ReviewerRoles,
    IReadOnlyList<GateEvidence> Available, IReadOnlyList<EvidenceReference> Submitted,
    string? Progress, string? Decision, bool Managed, bool CanDecide, bool OwnSubmission,
    IReadOnlyList<string> CompletedWork);

public sealed record ReadWorkstreamGatesRequest(Guid WorkstreamId, Guid? GateId = null)
{
    public bool IncludeReview { get; init; }
}

public sealed record SubmitWorkstreamGateRequest(
    Guid WorkstreamId,
    Guid GateId,
    long ExpectedRevision,
    IReadOnlyList<EvidenceReference> Evidence,
    string Summary,
    string IdempotencyKey)
{
    /// <summary>Save a manager's explanation without submitting incomplete evidence for approval.</summary>
    public bool ProgressOnly { get; init; }
}

public sealed record DecideWorkstreamGateRequest(
    Guid WorkstreamId,
    Guid GateId,
    long ExpectedRevision,
    string Decision,
    string Rationale,
    IReadOnlyList<ReviewFinding> Findings,
    string IdempotencyKey);

public static class DecisionStatuses
{
    public const string Pending = "Pending";
    public const string Decided = "Decided";
    public const string Cancelled = "Cancelled";
    public const string Superseded = "Superseded";
}

public sealed record DecisionOption(string Id, string Label, string? Description)
{
    public string? Impact { get; init; }
}

public sealed record DecisionRequest(
    Guid WorkstreamId,
    string TypeKey,
    string Summary,
    string AuthorityRuleKey,
    IReadOnlyList<DecisionOption> Options,
    string RecommendedOptionId,
    IReadOnlyList<EvidenceReference> Evidence,
    DateTimeOffset? DueAt,
    string BlockingImpact,
    Guid? SupersedesDecisionId,
    string IdempotencyKey,
    JsonElement? TypeData = null);

/// <summary>
/// Alternate payload for DecisionCapabilityNames.RequestV1. The requesting employee and installation
/// may withdraw their own unanswered request. The decision and expected revision identify one effect.
/// A withdrawal grants no authority and never selects an option.
/// </summary>
public sealed record WithdrawDecisionRequest(Guid WithdrawDecisionId, long ExpectedRevision, string Reason);

public sealed record ReadDecisionRequest(Guid? DecisionId = null, Guid? WorkstreamId = null, bool PendingOnly = false);

public sealed record DecideDecisionRequest(
    Guid DecisionId,
    long ExpectedRevision,
    string SelectedOptionId,
    string Rationale,
    string IdempotencyKey);

public sealed record DecisionRecord(
    Guid Id,
    Guid WorkstreamId,
    string TypeKey,
    string Summary,
    string AuthorityRuleKey,
    IReadOnlyList<DecisionOption> Options,
    string RecommendedOptionId,
    string? SelectedOptionId,
    string Status,
    string? Rationale,
    IReadOnlyList<EvidenceReference> Evidence,
    Guid? SupersedesDecisionId,
    Guid? SupersededByDecisionId,
    DateTimeOffset? DueAt,
    long Revision,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    JsonElement? TypeData = null)
{
    /// <summary>Platform-owned authorship; absent on older hosts. Never supplied by a model.</summary>
    public Guid? RequestedByOrganizationUserId { get; init; }
    public Guid? DecidedByOrganizationUserId { get; init; }
}

public static class ReviewFindingSeverities
{
    public const string Information = "Information";
    public const string Minor = "Minor";
    public const string Major = "Major";
    public const string Critical = "Critical";
}

public sealed record ReviewFinding(
    string Code,
    string Section,
    string Severity,
    bool Blocking,
    string Summary,
    string? RequiredFollowUp);

public sealed record StructuredArtifactDecisionRequest(
    Guid ArtifactId,
    Guid RevisionId,
    string RevisionDigest,
    string RubricTypeKey,
    string Disposition,
    IReadOnlyList<ReviewFinding> Findings,
    string? Comment,
    string IdempotencyKey,
    Guid? EvidenceConversationMessageId = null);

public sealed record TeamRosterV2Request(
    Guid? TeamId = null,
    Guid? WorkstreamId = null,
    int Page = 1,
    int PageSize = 50);

public sealed record GenericResourceEvent(
    Guid EventId,
    DateTimeOffset OccurredAt,
    AgentWorkContext Context,
    string AggregateType,
    Guid AggregateId,
    long Revision,
    string TypeKey,
    string Action,
    JsonElement Metadata);

public sealed record ReadToolchainCatalogRequest(
    string? ProfileKey = null,
    IReadOnlyList<string>? TargetKeys = null,
    IReadOnlyList<string>? RequiredOperations = null);

public sealed record ToolchainAdapterSummary(
    Guid Id,
    string Key,
    int Version,
    string DisplayName,
    string ProviderPackageId,
    IReadOnlyList<string> Operations,
    IReadOnlyList<string> TargetKeys,
    JsonElement Requirements,
    string DefinitionDigest,
    string CertificationStatus,
    DateTimeOffset? CertifiedAt);

public sealed record RequestBuildRequest(
    Guid WorkstreamId,
    Guid? TeamId,
    Guid ToolchainAdapterId,
    Guid? RepositoryId,
    string SourceRevision,
    string TargetKey,
    string Configuration,
    string IdempotencyKey);

public sealed record ReadBuildRequest(Guid? BuildId = null, Guid? WorkstreamId = null);

public sealed record BuildValidationReport(
    string TypeKey,
    string Status,
    string Summary,
    IReadOnlyList<ReviewFinding> Findings,
    IReadOnlyList<EvidenceReference> Evidence);

public sealed record ReportBuildRequest(
    Guid BuildId,
    long ExpectedRevision,
    string Status,
    IReadOnlyList<EvidenceReference> OutputAssets,
    JsonElement Provenance,
    IReadOnlyList<BuildValidationReport> Validations,
    string IdempotencyKey);

public sealed record DeliveryBuild(
    Guid Id,
    Guid WorkstreamId,
    Guid? TeamId,
    Guid ToolchainAdapterId,
    Guid? RepositoryId,
    string SourceRevision,
    string TargetKey,
    string Configuration,
    string Status,
    IReadOnlyList<EvidenceReference> OutputAssets,
    JsonElement Provenance,
    long Revision,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record ReadValidationRequest(Guid? ValidationId = null, Guid? BuildId = null, Guid? WorkstreamId = null);

public sealed record DeliveryValidation(
    Guid Id,
    Guid WorkstreamId,
    Guid BuildId,
    string TypeKey,
    string Status,
    string Summary,
    IReadOnlyList<ReviewFinding> Findings,
    IReadOnlyList<EvidenceReference> Evidence,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt);

public sealed record CreatePreviewRequest(Guid WorkstreamId, Guid BuildId, TimeSpan Lifetime, string IdempotencyKey);
public sealed record ReadPreviewRequest(Guid? PreviewId = null, Guid? WorkstreamId = null);

public sealed record DeliveryPreview(
    Guid Id,
    Guid WorkstreamId,
    Guid BuildId,
    string Status,
    string? AccessReference,
    DateTimeOffset ExpiresAt,
    DateTimeOffset CreatedAt);

public sealed record PlanEvaluationSessionRequest(
    Guid WorkstreamId,
    Guid? BuildId,
    string TypeKey,
    JsonElement Plan,
    string ConsentPolicyKey,
    string IdempotencyKey);

public sealed record ReadEvaluationSessionRequest(Guid? EvaluationSessionId = null, Guid? WorkstreamId = null);

public sealed record ReportEvaluationSessionRequest(
    Guid EvaluationSessionId,
    long ExpectedRevision,
    JsonElement Report,
    IReadOnlyList<EvidenceReference> Evidence,
    string IdempotencyKey);

public sealed record EvaluationSession(
    Guid Id,
    Guid WorkstreamId,
    Guid? BuildId,
    string TypeKey,
    JsonElement Plan,
    string ConsentPolicyKey,
    string Status,
    JsonElement Report,
    IReadOnlyList<EvidenceReference> Evidence,
    long Revision,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record ReadReleaseReadinessRequest(Guid? ReleaseReadinessId = null, Guid? WorkstreamId = null);

public sealed record SubmitReleaseReadinessRequest(
    Guid WorkstreamId,
    string TypeKey,
    IReadOnlyList<EvidenceReference> Evidence,
    IReadOnlyList<ReviewFinding> Findings,
    string IdempotencyKey);

public sealed record ReleaseReadiness(
    Guid Id,
    Guid WorkstreamId,
    string TypeKey,
    string Status,
    IReadOnlyList<EvidenceReference> Evidence,
    IReadOnlyList<ReviewFinding> Findings,
    long Revision,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record PublicationProposalRequest(
    Guid WorkstreamId,
    Guid ReleaseReadinessId,
    string ProviderKey,
    string DestinationKey,
    JsonElement PublicationMetadata,
    string IdempotencyKey);
