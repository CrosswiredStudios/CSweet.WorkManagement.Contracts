using System.Security.Cryptography;
using System.Text;

namespace CSweet.WorkManagement.Contracts;

/// <summary>Canonical capability names for the agent-facing work-management protocol.</summary>
public static class WorkManagementCapabilityNames
{
    public const string ExecutionRun = "work.execution.run";
    public const string OrchestrationRead = "work.orchestration.read";
    public const string OrchestrationPreflight = "work.orchestration.preflight";
    public const string OrchestrationReplanV1 = "work.orchestration.replan.v1";
    public const string OrchestrationStart = "work.orchestration.start";
    public const string OrchestrationPause = "work.orchestration.pause";
    public const string OrchestrationResume = "work.orchestration.resume";
    public const string OrchestrationCancel = "work.orchestration.cancel";
    public const string OrchestrationDecideApproval = "work.orchestration.approval.decide";
    public const string OrchestrationRetry = "work.orchestration.retry";
    public const string BoardRead = "work.board.read";
    public const string BoardCreate = "work.board.create";
    public const string BoardConfigure = "work.board.configure";
    public const string BoardConfigureColumns = "work.board.columns.configure";
    public const string OrchestrationConfigureSoftwareTemplate = "work.orchestration.software-template.configure";
    public const string OrchestrationConfigureProfileV1 = "work.orchestration.profile.configure.v1";
    public const string FlowMetricsReadV1 = "work.flow-metrics.read.v1";
    public const string ItemRead = "work.item.read";
    public const string ItemCreate = "work.item.create";
    public const string ItemTypesReadV1 = "work.item.types.read.v1";
    public const string ItemPlanningReviseV1 = "work.item.planning.revise.v1";
    public const string PlanningChangeSetV1 = "work.item.planning.change-set.v1";
    public const string ItemApprovalDecideV1 = "work.item.approval.decide.v1";
    public const string ItemFinalizeDelivery = "work.item.delivery.finalize";
    public const string ItemComment = "work.item.comment";
    public const string ItemCommentsRead = "work.item.comments.read";
    public const string ItemCommentUpdateV1 = "work.item.comment.update.v1";
    public const string ItemCommentDeleteV1 = "work.item.comment.delete.v1";
    public const string ItemEstimate = "work.item.estimate";
    public const string ItemStart = "work.item.start";
    public const string ItemMove = "work.item.move";
    public const string ItemComplete = "work.item.complete";
    public const string ItemCancel = "work.item.cancel";
    public const string ItemReopen = "work.item.reopen";
    public const string ItemTransfer = "work.item.transfer";
    public const string ItemQualitySubmit = "work.item.quality.submit";
    public const string SprintRead = "work.sprint.read";
    public const string SprintCreate = "work.sprint.create";
    public const string SprintStart = "work.sprint.start";
    public const string SprintComplete = "work.sprint.complete";
    public const string SprintCancel = "work.sprint.cancel";
    public const string SprintManageScope = "work.sprint.scope.manage";
    public const string SprintManageCapacity = "work.sprint.capacity.manage";
    public const string SprintCarryOver = "work.sprint.carryover";
    public const string SprintReadReports = "work.sprint.report.read";
    public const string AutomationRead = "work.automation.read";
    public const string AutomationManage = "work.automation.manage";
    public const string PersonalTodoRead = "work.personal-todo.read.v1";
    public const string PersonalTodoAdd = "work.personal-todo.add.v1";
    public const string PersonalTodoReorder = "work.personal-todo.reorder.v1";
    public const string PersonalTodoRequeue = "work.personal-todo.requeue.v1";
    public const string PersonalTodoActivate = "work.personal-todo.activate.v1";
    public const string PersonalTodoClaim = "work.personal-todo.claim.v1";
    public const string PersonalTodoComplete = "work.personal-todo.complete.v1";
    public const string PersonalTodoBlock = "work.personal-todo.block.v1";
    public const string PersonalTodoRelease = "work.personal-todo.release.v1";
    public const string PersonalTodoDefer = "work.personal-todo.defer.v1";
    public const string PersonalTodoUpdate = "work.personal-todo.update.v1";
    public const string PersonalTodoArchive = "work.personal-todo.archive.v1";
    public const string PersonalTodoRestore = "work.personal-todo.restore.v1";
    public const string PersonalTodoCancel = "work.personal-todo.cancel.v1";

    public static IReadOnlySet<string> All { get; } = new HashSet<string>(
    [
        BoardRead, BoardCreate, BoardConfigure, BoardConfigureColumns,
        ItemRead, ItemCreate, ItemTypesReadV1, ItemPlanningReviseV1, ItemApprovalDecideV1,
        ItemFinalizeDelivery, ItemComment, ItemCommentsRead, ItemCommentUpdateV1, ItemCommentDeleteV1,
        ItemEstimate, ItemMove, ItemTransfer, ItemCancel, PlanningChangeSetV1,
        SprintRead, SprintCreate,
        SprintManageScope, SprintManageCapacity, SprintCarryOver, SprintReadReports,
        OrchestrationRead, OrchestrationPreflight, OrchestrationStart, OrchestrationReplanV1, OrchestrationPause,
        OrchestrationResume, OrchestrationCancel, OrchestrationRetry, OrchestrationDecideApproval,
        OrchestrationConfigureSoftwareTemplate, OrchestrationConfigureProfileV1,
        FlowMetricsReadV1, ExecutionRun,
        PersonalTodoRead, PersonalTodoAdd, PersonalTodoReorder, PersonalTodoRequeue,
        PersonalTodoActivate,
        PersonalTodoClaim, PersonalTodoComplete, PersonalTodoBlock, PersonalTodoRelease,
        PersonalTodoDefer,
        PersonalTodoUpdate, PersonalTodoArchive, PersonalTodoRestore, PersonalTodoCancel
    ], StringComparer.Ordinal);
}

public static class WorkItemKinds
{
    public const string Initiative = "Initiative";
    public const string Epic = "Epic";
    public const string Story = "Story";
    public const string Task = "Task";
    public const string Bug = "Bug";
}

public static class WorkItemExecutionModes
{
    public const string Container = "Container";
    public const string Executable = "Executable";

    public static IReadOnlySet<string> All { get; } = new HashSet<string>(
        [Container, Executable], StringComparer.Ordinal);

    public static string DefaultForKind(string kind) =>
        kind is WorkItemKinds.Initiative or WorkItemKinds.Epic ? Container : Executable;
}

/// <summary>Platform-owned board profiles. A profile becomes immutable after the first item.</summary>
public static class WorkBoardProfileKeys
{
    public const string GeneralWorkV1 = "general-work.v1";
    public const string SoftwareDeliveryV1 = "software-delivery.v1";
    public const string SoftwareDeliveryV2 = "software-delivery.v2";
    public const string ProjectDeliveryV2 = "project-delivery.v2";
}

/// <summary>Stable provider-neutral work type keys. Kind is derived from these definitions.</summary>
public static class WorkItemTypeKeys
{
    public const string WorkflowTicketV1 = "work.workflow-ticket.v1";
    public const string GeneralInitiativeV1 = "general.initiative.v1";
    public const string GeneralEpicV1 = "general.epic.v1";
    public const string GeneralStoryV1 = "general.story.v1";
    public const string GeneralTaskV1 = "general.task.v1";
    public const string SoftwareEpicV1 = "software.epic.v1";
    public const string SoftwareStoryV1 = "software.story.v1";
    public const string SoftwareTaskV1 = "software.task.v1";
    public const string SoftwareEpicV2 = "software.epic.v2";
    public const string SoftwareStoryV2 = "software.story.v2";
    public const string SoftwareTaskV2 = "software.task.v2";
    public const string ProjectEpicV2 = "project.epic.v2";
    public const string ProjectStoryV2 = "project.story.v2";
    public const string ProjectTaskV2 = "project.task.v2";
}

public static class WorkItemApprovalPolicyKeys
{
    public const string SoftwareArchitectureReviewV1 = "software.architecture-review.v1";
}

public static class WorkItemTypeProviderKeys
{
    public const string Platform = "com.csweet.platform.work-types";
}

public static class WorkItemApprovalStatuses
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string ChangesRequested = "ChangesRequested";
    public const string Waived = "Waived";

    public static IReadOnlySet<string> All { get; } = new HashSet<string>(
        [Pending, Approved, ChangesRequested, Waived], StringComparer.Ordinal);
}

public sealed record WorkBoardProfileDefinition(
    string Key,
    string DisplayName,
    IReadOnlyList<string> PermittedTypeKeys,
    string? OrchestrationTemplateKey);

public sealed record WorkItemApprovalPolicyDefinition(
    string Key,
    string DisplayName,
    string ProviderKey,
    string RequiredRoleCategory);

public sealed record WorkItemTypeDefinition(
    string Key,
    string DisplayName,
    string Kind,
    IReadOnlyList<string> CompatibleBoardProfiles,
    IReadOnlyList<string> PermittedParentTypeKeys,
    string ProviderKey,
    IReadOnlyList<string> RequiredApprovalPolicyKeys)
{
    public string ExecutionMode { get; init; } = WorkItemExecutionModes.DefaultForKind(Kind);
}

public sealed record WorkItemTypeCatalog(
    long Revision,
    IReadOnlyList<WorkBoardProfileDefinition> BoardProfiles,
    IReadOnlyList<WorkItemTypeDefinition> Types,
    IReadOnlyList<WorkItemApprovalPolicyDefinition> ApprovalPolicies);

public sealed record ReadWorkItemTypesRequest(string? BoardProfileKey = null, Guid? BoardId = null);

public sealed record WorkItemProposalProvenance(
    Guid CoordinationSessionId,
    string ArtifactDigest,
    string ProposalItemKey);

public sealed record WorkItemApproval(
    Guid Id,
    string PolicyKey,
    string Status,
    long PlanningRevision,
    Guid? ApproverEmployeeId,
    Guid? ApproverInstallationId,
    string RequiredRoleCategory,
    string? ArtifactDigest,
    Guid? CoordinationSessionId,
    string? Rationale,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public string? ManagerWaiverSource { get; init; }
}

public static class WorkPriorities
{
    public const string Low = "Low";
    public const string Medium = "Medium";
    public const string High = "High";
    public const string Critical = "Critical";
}

public static class WorkStatuses
{
    public const string Backlog = "Backlog";
    public const string Ready = "Ready";
    public const string Assigned = "Assigned";
    public const string Running = "Running";
    public const string WaitingForApproval = "WaitingForApproval";
    public const string Completed = "Completed";
    public const string Failed = "Failed";
    public const string Blocked = "Blocked";
    public const string Cancelled = "Cancelled";
}

public static class WorkBoardKinds
{
    public const string Standard = "Standard";
    public const string Personal = "Personal";
}

public static class WorkItemMentionFields
{
    public const string Title = "Title";
    public const string Description = "Description";

    public static IReadOnlySet<string> All { get; } = new HashSet<string>(
        [Title, Description], StringComparer.Ordinal);
}

public sealed record WorkItemMentionInput(
    Guid OrganizationUserId,
    string Field,
    int Offset,
    int Length);

public sealed record WorkItemMentionSpan(
    Guid OrganizationUserId,
    string DisplayName,
    string EmployeeType,
    string Field,
    int Offset,
    int Length,
    string DisplayText);

public static class WorkAssignmentRelationships
{
    public const string DirectAssignee = "DirectAssignee";
    public const string AccountableOwner = "AccountableOwner";
    public const string StageAssignee = "StageAssignee";
    public const string StageAgent = "StageAgent";
}

/// <summary>
/// Canonical work-item shape shared by standard boards, personal boards, employee views,
/// and agent-facing compatibility adapters.
/// </summary>
public sealed record WorkItemResponse(
    Guid Id,
    Guid OrganizationId,
    Guid BoardId,
    Guid ColumnId,
    string Kind,
    string Title,
    string Description,
    string Status,
    string Priority,
    long Rank,
    long Revision,
    DateTimeOffset? DueDate,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? ArchivedAt = null)
{
    public string TypeKey { get; init; } = string.Empty;
    public long PlanningRevision { get; init; }
    public string? Identifier { get; init; }
    public Guid? SprintId { get; init; }
    public decimal? EstimatePoints { get; init; }
    public WorkItemProvenance? Provenance { get; init; }
    public WorkAssignmentMetadata? Assignment { get; init; }
    public WorkItemExecutionMetadata? Execution { get; init; }
    public IReadOnlyList<WorkItemMentionSpan> Mentions { get; init; } = [];
    public IReadOnlyList<WorkItemApproval> Approvals { get; init; } = [];
    public WorkItemProposalProvenance? ProposalProvenance { get; init; }
}

public sealed record WorkItemProvenance(
    Guid? CreatedByOrganizationUserId,
    Guid? SourceConversationId,
    Guid? SourceMessageId,
    string? CorrelationId,
    string? CausationId,
    string? IdempotencyKey);

public sealed record WorkAssignmentMetadata(
    Guid? AssignedEmployeeId,
    Guid? AssignedAgentInstallationId,
    Guid? AccountableOrganizationUserId,
    IReadOnlyList<string> Relationships);

public sealed record WorkItemExecutionMetadata(
    string? ResultSummary,
    string? BlockReason,
    Guid? ClaimEventId,
    DateTimeOffset? ClaimExpiresAt);

public static class WorkAutomationOperations
{
    public const string Create = "Create";
    public const string Update = "Update";
    public const string Delete = "Delete";
}

public static class WorkAutomationTriggers
{
    public const string ItemCreated = "item.created";
    public const string ItemMoved = "item.moved";
    public const string ItemCompleted = "item.completed";
    public const string ItemCancelled = "item.cancelled";
    public const string ItemReopened = "item.reopened";
    public const string ItemSprintAssigned = "item.sprint.assigned";
    public const string ItemSprintRemoved = "item.sprint.removed";
    public const string ItemEstimateChanged = "item.estimate.changed";
    public const string CommentCreated = "comment.created";
}

public static class WorkItemEvents
{
    public const string Assigned = "work.item.assigned.v1";
    public const string ApprovalRequired = "com.csweet.work.item.approval-required.v1";
    public const string ApprovalDecided = "com.csweet.work.item.approval-decided.v1";
}

public static class PersonalTodoEvents
{
    public const string Available = "com.csweet.work.personal-todo.available.v1";
}

public static class PersonalTodoCapabilities
{
    public const string Read = WorkManagementCapabilityNames.PersonalTodoRead;
    public const string Add = WorkManagementCapabilityNames.PersonalTodoAdd;
    public const string Reorder = WorkManagementCapabilityNames.PersonalTodoReorder;
    public const string Requeue = WorkManagementCapabilityNames.PersonalTodoRequeue;
    public const string Activate = WorkManagementCapabilityNames.PersonalTodoActivate;
    public const string Claim = WorkManagementCapabilityNames.PersonalTodoClaim;
    public const string Complete = WorkManagementCapabilityNames.PersonalTodoComplete;
    public const string Block = WorkManagementCapabilityNames.PersonalTodoBlock;
    public const string Release = WorkManagementCapabilityNames.PersonalTodoRelease;
    public const string Defer = WorkManagementCapabilityNames.PersonalTodoDefer;
    public const string Update = WorkManagementCapabilityNames.PersonalTodoUpdate;
    public const string Archive = WorkManagementCapabilityNames.PersonalTodoArchive;
    public const string Restore = WorkManagementCapabilityNames.PersonalTodoRestore;
}

public static class PersonalTodoStatuses
{
    public const string Backlog = "Backlog";
    public const string Ready = "Ready";
    public const string Running = "Running";
    public const string Completed = "Completed";
    public const string Blocked = "Blocked";
    public const string Cancelled = "Cancelled";
}

public sealed record PersonalTodoBoard(
    Guid BoardId,
    Guid OwnerOrganizationUserId,
    string OwnerDisplayName,
    Guid? ManagerOrganizationUserId,
    string? ManagerDisplayName,
    long Revision,
    IReadOnlyList<PersonalTodoItem> Items);

public sealed record PersonalTodoMention(
    Guid OrganizationUserId,
    string DisplayName,
    string EmployeeType);

public sealed record PersonalTodoWaitState(
    DateTimeOffset NextReviewAt,
    string Reason,
    Guid? WaitingOnOrganizationUserId = null)
{
    /// <summary>Exact authorized resource state awaited by this work. Notifications are only wake hints.</summary>
    public PersonalTodoDependency? Dependency { get; init; }
}

/// <summary>A durable dependency reference, independent of agent identity, SDK inheritance or reason wording.</summary>
public sealed record PersonalTodoDependency(string Kind, Guid ResourceId, string ObservedVersion);

public static class PersonalTodoDependencyKinds
{
    public const string ResourceChange = "resource-change.v1";
}

/// <summary>Optional authoritative source links for a personal management commitment.</summary>
public sealed record PersonalTodoWorkContext(
    Guid? WorkstreamId = null,
    Guid? TeamId = null,
    Guid? BoardId = null,
    Guid? WorkItemId = null,
    Guid? SprintId = null,
    Guid? GateId = null,
    Guid? DecisionId = null,
    Guid? CoordinationSessionId = null,
    string? SourceFingerprint = null,
    Guid? IssueId = null,
    Guid? IssueCommissionId = null)
{
    /// <summary>Optional public intent marker. A purpose never grants access or execution.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? Purpose { get; init; }
}
public static class PersonalWorkPurposes { public const string CollaborationTracking = "collaboration-tracking"; }

public sealed record PersonalTodoItem(
    Guid Id,
    Guid BoardId,
    Guid OwnerOrganizationUserId,
    Guid CreatedByOrganizationUserId,
    string CreatedByDisplayName,
    string Title,
    string Description,
    string Status,
    string Priority,
    long Rank,
    long Revision,
    DateTimeOffset? DueDate,
    Guid? SourceConversationId,
    Guid? SourceMessageId,
    IReadOnlyList<PersonalTodoMention> Mentions,
    string? ResultSummary,
    string? BlockReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? ArchivedAt = null)
{
    public bool IsExecutable { get; init; } = true;
    public IReadOnlyList<WorkItemMentionSpan> MentionSpans { get; init; } = [];
    public string? CorrelationId { get; init; }
    public string Kind { get; init; } = "Task";
    public Guid? ParentItemId { get; init; }
    public Guid? PlanRootId { get; init; }
    public string? PlanExecution { get; init; }
    public IReadOnlyList<string> AcceptanceCriteria { get; init; } = [];
    public PersonalTodoWaitState? Wait { get; init; }
    public PersonalTodoWorkContext? WorkContext { get; init; }
}

public sealed record PersonalTodoDirectory(
    IReadOnlyList<PersonalTodoBoard> Boards,
    Guid? CurrentOrganizationUserId = null);

public sealed record AddPersonalTodoItemRequest(
    string Title,
    string? Description,
    string Priority,
    DateTimeOffset? DueDate,
    string IdempotencyKey,
    Guid? TargetOrganizationUserId = null,
    Guid? SourceConversationId = null,
    Guid? SourceMessageId = null,
    string? CorrelationId = null,
    string? CausationId = null,
    IReadOnlyList<WorkItemMentionInput>? Mentions = null)
{
    public bool StartInBacklog { get; init; }
    public PersonalTodoWorkContext? WorkContext { get; init; }
}

public sealed record ActivatePersonalTodoItemRequest(
    Guid ItemId,
    long ExpectedRevision,
    string IdempotencyKey);

public sealed record UpdatePersonalTodoItemRequest(
    Guid ItemId,
    string Title,
    string? Description,
    string Priority,
    DateTimeOffset? DueDate,
    long ExpectedRevision,
    string IdempotencyKey,
    IReadOnlyList<WorkItemMentionInput>? Mentions = null)
{
    public PersonalTodoWorkContext? WorkContext { get; init; }
}

public sealed record ArchivePersonalTodoItemRequest(
    Guid ItemId,
    long ExpectedRevision,
    string IdempotencyKey);

public sealed record RestorePersonalTodoItemRequest(
    Guid ItemId,
    long ExpectedRevision,
    string IdempotencyKey);

public sealed record SetHumanPersonalTodoStatusRequest(
    Guid ItemId,
    string Status,
    long ExpectedRevision,
    string? Summary,
    string? Reason,
    string IdempotencyKey);

public sealed record ReorderPersonalTodoItemRequest(
    Guid ItemId,
    Guid? BeforeItemId,
    long ExpectedRevision,
    string IdempotencyKey);

public sealed record RequeuePersonalTodoItemRequest(
    Guid ItemId,
    long ExpectedRevision,
    string IdempotencyKey)
{
    /// <summary>Wake the existing owner to reconcile changed inputs before retrying a linked collaboration.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool ReconcileOnly { get; init; }
}

public sealed record ClaimPersonalTodoItemRequest(
    Guid EventId,
    string IdempotencyKey)
{
    /// <summary>Optional exact Ready item selected after an agent-owned pre-claim review.</summary>
    public Guid? ItemId { get; init; }
    /// <summary>Required with <see cref="ItemId"/> to fence a stale pre-claim decision.</summary>
    public long? ExpectedRevision { get; init; }
}

public sealed record PersonalTodoClaim(
    PersonalTodoItem? Item);

public sealed record CompletePersonalTodoItemRequest(
    Guid ItemId,
    Guid EventId,
    long ExpectedRevision,
    string? Summary,
    string IdempotencyKey);

public sealed record BlockPersonalTodoItemRequest(
    Guid ItemId,
    Guid EventId,
    long ExpectedRevision,
    string Reason,
    string IdempotencyKey);

public sealed record ReleasePersonalTodoItemRequest(
    Guid ItemId,
    Guid EventId,
    long ExpectedRevision,
    string IdempotencyKey)
{
    /// <summary>
    /// Releases the transient execution claim without returning the item to Ready. The item stays
    /// visibly in progress until an external event requeues it for completion.
    /// </summary>
    public bool KeepInProgress { get; init; }
}

public sealed record DeferPersonalTodoItemRequest(
    Guid ItemId,
    Guid EventId,
    long ExpectedRevision,
    DateTimeOffset NextReviewAt,
    string Reason,
    Guid? WaitingOnOrganizationUserId,
    string IdempotencyKey)
{
    public PersonalTodoDependency? Dependency { get; init; }
}

public sealed record PersonalTodoAvailableEvent(
    Guid OwnerOrganizationUserId,
    Guid BoardId,
    Guid TriggerItemId);

public sealed record WorkBoardListRequest(string? Search = null, bool IncludeArchived = false);
public sealed record WorkBoardReference(Guid BoardId);
public sealed record WorkItemReference(Guid BoardId, Guid ItemId);
public sealed record CreateWorkBoardRequest(string Name, string? Description, string IdempotencyKey)
{
    public Guid? TeamId { get; init; }
    public Guid? WorkstreamId { get; init; }
    public string? Key { get; init; }
    public string ProfileKey { get; init; } = WorkBoardProfileKeys.GeneralWorkV1;
}
public sealed record ConfigureWorkBoardRequest(
    Guid BoardId,
    long ExpectedRevision,
    string Name,
    string? Description,
    string IdempotencyKey);
public sealed record WorkBoardSummary(
    Guid Id, string Name, string Description, bool IsDefault, bool IsArchived,
    long Revision, IReadOnlyList<string> AllowedActions)
{
    public Guid? TeamId { get; init; }
    public Guid? WorkstreamId { get; init; }
    public Guid? ManagerOrganizationUserId { get; init; }
    public string? Key { get; init; }
    public string ProfileKey { get; init; } = WorkBoardProfileKeys.GeneralWorkV1;
}
public sealed record WorkBoardColumn(
    Guid Id, string Name, string Category, int Position, string WipPolicy, int? WipLimit);
public sealed record WorkBoardColumnConfiguration(
    Guid? Id, string Name, string Category, string WipPolicy, int? WipLimit = null);
public sealed record ConfigureWorkBoardColumnsRequest(
    Guid BoardId,
    long ExpectedRevision,
    IReadOnlyList<WorkBoardColumnConfiguration> Columns,
    string IdempotencyKey);
public sealed record TeamRepositoryOptionsRequest(Guid TeamId);
public sealed record TeamRepositoryOption(
    Guid RepositoryId,
    string Name,
    string Provider,
    string CanonicalPath,
    string DefaultBranch,
    string DeliveryKind);
public sealed record SoftwareDevelopmentBrief(
    Guid RepositoryId,
    string EnvironmentProfile,
    IReadOnlyList<string> Requirements,
    IReadOnlyList<string> AcceptanceCriteria,
    IReadOnlyList<string>? Constraints = null)
{
    public Guid? QualityGateColumnId { get; init; }
    public IReadOnlyList<QualityFinding>? ReworkFindings { get; init; }
}
public sealed record SoftwareQualityBrief(
    Guid RepositoryId,
    string SourceCommitSha,
    string Provider,
    string DeliveryKind,
    Uri? PullRequestUrl,
    IReadOnlyList<string> Requirements,
    IReadOnlyList<string> AcceptanceCriteria,
    int QualityCycle,
    int MaximumReworkCycles,
    IReadOnlyList<string>? Constraints = null);
public sealed record WorkItemDeliverySpecification(
    Guid RepositoryId,
    IReadOnlyList<string> Requirements,
    IReadOnlyList<string> AcceptanceCriteria,
    IReadOnlyList<string>? Constraints = null)
{
    public string BaseBranch { get; init; } = string.Empty;
    public string DeliveryKind { get; init; } = "Code";
    public Guid? DeliveryPlanId { get; init; }
    public Guid? QualityGateColumnId { get; init; }
    public IReadOnlyList<Guid> DependencyItemIds { get; init; } = [];
    public bool IsQaTrackingDefect { get; init; }
}
public sealed record WorkItemPlanningSpecification(
    IReadOnlyList<string> Requirements,
    IReadOnlyList<string> AcceptanceCriteria,
    IReadOnlyList<string>? Constraints = null)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public WorkItemWorkflowDefinition? Workflow { get; init; }
    public string DeliveryKind { get; init; } = "Code";
    public IReadOnlyList<Guid> DependencyItemIds { get; init; } = [];
    public PersonalWorkPlanLink? PersonalPlan { get; init; }
    public IReadOnlyList<WorkTechnicalDelegationRecommendation> DelegationRecommendations { get; init; } = [];
    /// <summary>Digest of the exact approved coordination design that governs this planned item.</summary>
    public string? ArchitectureArtifactDigest { get; init; }
    /// <summary>Digest of an exact approved artifact package used as planning evidence.</summary>
    public ArtifactPackageDigest? ArtifactPackageDigest { get; init; }
    /// <summary>
    /// Evidence the candidate must carry, declared by planning so the author, the technical reviewer and QA
    /// apply one rule. <c>null</c>: not declared (planned before 5.4.0); consumers may use their legacy rules.
    /// Empty: planning declared that no special verification is required.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WorkItemVerificationRequirement>? Verifications { get; init; }
}

/// <summary>Verification kinds a ticket can require of its candidate.</summary>
public static class WorkItemVerificationKinds
{
    /// <summary>Launch the built web output in real Chromium; record page errors, failed assets, the visible surface and a screenshot.</summary>
    public const string BrowserSmoke = "browser-smoke";

    /// <summary>
    /// The standard browser-smoke receipt: the author's validations contain this standalone command, followed by the
    /// workspace-relative build directory and <c>--canvas</c> when a canvas is required, with exit code 0.
    /// </summary>
    public const string BrowserSmokeReceiptCommand = "node .csweet/browser-smoke.cjs";

    /// <summary>
    /// Drive the built web output in real Chromium and observe the behavior named by
    /// <see cref="WorkItemVerificationRequirement.CriterionIndexes"/>. Criteria not listed need no live interaction evidence.
    /// </summary>
    public const string BrowserInteraction = "browser-interaction";

    /// <summary>
    /// The standard browser-scenarios receipt (5.7.0), required with <see cref="BrowserInteraction"/>: the author's
    /// validations contain this standalone command with the workspace-relative build directory, optionally followed by
    /// <c>--record &lt;path.md&gt;</c> pairs naming observation records the run regenerated, with exit code 0. The runner
    /// opens the build with <see cref="ScenarioQueryParameter"/>, calls <c>window.csweetScenarios.run()</c> and judges
    /// each check from its expected and observed values; the page never declares its own result.
    /// </summary>
    public const string BrowserScenariosReceiptCommand = "node .csweet/browser-scenarios.cjs";

    /// <summary>Query parameter the scenario runner adds; a page may install its scenario harness only when present.</summary>
    public const string ScenarioQueryParameter = "csweet-scenarios";

    public static IReadOnlyList<string> All { get; } = [BrowserSmoke, BrowserInteraction];
}

/// <summary>One piece of evidence a ticket's candidate must carry.</summary>
public sealed record WorkItemVerificationRequirement(string Kind)
{
    /// <summary>Additional observation surfaces needed beyond the packaged application.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? RequiredSurfaces { get; init; }
    /// <summary>The page must show a canvas (game renderers).</summary>
    public bool RequireCanvas { get; init; }
    /// <summary>The renderer must obtain a WebGL context.</summary>
    public bool RequireWebGl { get; init; }
    /// <summary>Viewport widths to check. Empty means the checker's default desktop width.</summary>
    public IReadOnlyList<int> ViewportWidths { get; init; } = [];
    /// <summary>
    /// Zero-based indexes into the ticket's acceptance criteria that this requirement covers. Required for
    /// <see cref="WorkItemVerificationKinds.BrowserInteraction"/>; omitted from JSON when null.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? CriterionIndexes { get; init; }
}

/// <summary>Shared reading and validation of declared verification requirements.</summary>
public static class WorkItemVerifications
{
    public const int MaxRequirements = 4;
    public const int MaxViewportWidths = 4;
    public const int MinViewportWidth = 320;
    public const int MaxViewportWidth = 3840;
    public const int MaxCriterionIndexes = 24;

    /// <summary>True when planning declared its verification requirements, including an explicit "none".</summary>
    public static bool IsDeclared(WorkItemPlanningSpecification? planning) => planning?.Verifications is not null;

    /// <summary>The declared real-browser requirement, if any.</summary>
    public static WorkItemVerificationRequirement? BrowserSmoke(WorkItemPlanningSpecification? planning) =>
        planning?.Verifications?.FirstOrDefault(v => v.Kind == WorkItemVerificationKinds.BrowserSmoke);

    /// <summary>The declared live-interaction requirement, if any.</summary>
    public static WorkItemVerificationRequirement? BrowserInteraction(WorkItemPlanningSpecification? planning) =>
        planning?.Verifications?.FirstOrDefault(v => v.Kind == WorkItemVerificationKinds.BrowserInteraction);

    /// <summary>
    /// Acceptance criteria (by zero-based index) that need live browser interaction evidence. Empty when none are declared.
    /// </summary>
    public static IReadOnlyList<int> InteractionCriteria(WorkItemPlanningSpecification? planning) =>
        BrowserInteraction(planning)?.CriterionIndexes ?? [];

    /// <summary>
    /// True when one executed validation is a passing browser-smoke receipt that meets the requirement:
    /// the standard command with a build directory, <c>--canvas</c> when required, succeeded with exit code 0.
    /// </summary>
    public static bool IsBrowserSmokeReceipt(string? command, bool succeeded, int exitCode, WorkItemVerificationRequirement requirement)
    {
        if (!succeeded || exitCode != 0 || string.IsNullOrWhiteSpace(command)) return false;
        var parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var prefix = WorkItemVerificationKinds.BrowserSmokeReceiptCommand.Split(' ');
        if (parts.Length < prefix.Length + 1 || !parts.Take(prefix.Length).SequenceEqual(prefix, StringComparer.Ordinal)) return false;
        var arguments = parts.Skip(prefix.Length).ToArray();
        // One build directory, optionally --canvas; nothing chained.
        if (arguments[0].StartsWith('-') || arguments.Skip(1).Any(a => a != "--canvas") || arguments.Length > 2) return false;
        return !requirement.RequireCanvas || arguments.Contains("--canvas", StringComparer.Ordinal);
    }

    /// <summary>
    /// True when one executed validation is a passing browser-scenarios receipt: the standard command, one
    /// workspace-relative build directory, optional <c>--record &lt;path.md&gt;</c> pairs, nothing chained, exit code 0.
    /// </summary>
    public static bool IsBrowserScenariosReceipt(string? command, bool succeeded, int exitCode)
    {
        if (!succeeded || exitCode != 0 || string.IsNullOrWhiteSpace(command)) return false;
        var parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var prefix = WorkItemVerificationKinds.BrowserScenariosReceiptCommand.Split(' ');
        if (parts.Length < prefix.Length + 1 || !parts.Take(prefix.Length).SequenceEqual(prefix, StringComparer.Ordinal)) return false;
        var arguments = parts.Skip(prefix.Length).ToArray();
        if (!IsRelativePath(arguments[0]) || (arguments.Length - 1) % 2 != 0) return false;
        for (var i = 1; i < arguments.Length; i += 2)
            if (arguments[i] != "--record" || !IsRelativePath(arguments[i + 1]) ||
                !arguments[i + 1].EndsWith(".md", StringComparison.OrdinalIgnoreCase)) return false;
        return true;
    }

    /// <summary>Observation records a browser-scenarios receipt regenerated, in command order.</summary>
    public static IReadOnlyList<string> ScenarioRecords(string? command)
    {
        if (!IsBrowserScenariosReceipt(command, true, 0)) return [];
        var arguments = command!.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var records = new List<string>();
        for (var i = 0; i < arguments.Length - 1; i++)
            if (arguments[i] == "--record") records.Add(arguments[i + 1]);
        return records;
    }

    // Workspace-relative, no traversal, no shell syntax.
    private static bool IsRelativePath(string value) =>
        value.Length is > 0 and <= 240 && !value.StartsWith('-') && !value.StartsWith('/') &&
        value.Split('/').All(x => x.Length > 0 && x != ".." && x.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-'));

    /// <summary>Problems with a declaration; empty when it is valid. <c>null</c> (not declared) is valid.</summary>
    public static IReadOnlyList<string> Validate(IReadOnlyList<WorkItemVerificationRequirement>? verifications)
    {
        var issues = new List<string>();
        if (verifications is null) return issues;
        if (verifications.Count > MaxRequirements) issues.Add($"Declare at most {MaxRequirements} verification requirements.");
        foreach (var requirement in verifications)
        {
            if (requirement is null) { issues.Add("A verification requirement is empty."); continue; }
            if (!WorkItemVerificationKinds.All.Contains(requirement.Kind, StringComparer.Ordinal))
                issues.Add($"Unknown verification kind '{requirement.Kind}'. Use one of: {string.Join(", ", WorkItemVerificationKinds.All)}.");
            if (requirement.Kind == WorkItemVerificationKinds.BrowserInteraction)
            {
                var indexes = requirement.CriterionIndexes ?? [];
                if (indexes.Count is 0 or > MaxCriterionIndexes || indexes.Distinct().Count() != indexes.Count || indexes.Any(i => i < 0))
                    issues.Add($"A browser-interaction requirement names 1-{MaxCriterionIndexes} distinct, zero-based acceptance criterion indexes.");
            }
            else if (requirement.CriterionIndexes is not null)
                issues.Add($"Only {WorkItemVerificationKinds.BrowserInteraction} names criterion indexes.");
            var widths = requirement.ViewportWidths ?? [];
            if (widths.Count > MaxViewportWidths || widths.Distinct().Count() != widths.Count ||
                widths.Any(w => w < MinViewportWidth || w > MaxViewportWidth))
                issues.Add($"Viewport widths must be distinct, at most {MaxViewportWidths}, each {MinViewportWidth}-{MaxViewportWidth} pixels.");
        }
        if (verifications.Where(v => v is not null).GroupBy(v => v.Kind, StringComparer.Ordinal).Any(g => g.Count() > 1))
            issues.Add("Declare each verification kind once.");
        return issues;
    }

    /// <summary>Return the evidence gap before dispatch. A source checkout can also test a locally built
    /// site, but it cannot stand in for an independent check of a specific deployed package.</summary>
    public static string? VerificationGap(WorkItemPlanningSpecification? planning)
    {
        var surfaces = planning?.Verifications?.SelectMany(v => v.RequiredSurfaces ?? []).Distinct().ToArray() ?? [];
        // Older plans lack typed surfaces. Ask for clarification on explicit server commands
        // paired with a browser obligation. Never silently convert them to static-site checks.
        if (surfaces.Length == 0 && BrowserSmoke(planning) != null &&
            planning?.AcceptanceCriteria?.Any(c => c != null && System.Text.RegularExpressions.Regex.IsMatch(c,
                @"\bnpm\s+run\s+(?:dev|preview)\b", System.Text.RegularExpressions.RegexOptions.CultureInvariant)) == true)
            return "Project manager must identify the browser origin for development or preview commands. Declare the required QA surfaces and arrange isolated service access if needed.";
        if (surfaces.Any(s => s is not ("source" or "packaged-site")))
            return "Project manager must arrange an isolated QA runner for the requested service or preview origin before review. Packaged-site checks cannot prove server behavior.";
        if (surfaces.Contains("packaged-site") && (surfaces.Contains("source") ||
            planning?.Constraints?.Contains("QA requires source inspection.", StringComparer.Ordinal) == true))
            return "Project manager must arrange source inspection and packaged-site evidence on the same revision before QA.";
        return null;
    }

    /// <summary>
    /// <see cref="Validate(IReadOnlyList{WorkItemVerificationRequirement}?)"/> plus checks against the planning itself:
    /// interaction criterion indexes must name existing acceptance criteria, and live interaction needs a browser-smoke requirement.
    /// </summary>
    public static IReadOnlyList<string> ValidatePlanning(WorkItemPlanningSpecification? planning)
    {
        var issues = Validate(planning?.Verifications).ToList();
        if (VerificationGap(planning) is string gap) issues.Add(gap);
        if (BrowserInteraction(planning) is not { } interaction) return issues;
        var count = planning!.AcceptanceCriteria?.Count ?? 0;
        if ((interaction.CriterionIndexes ?? []).Any(i => i >= count))
            issues.Add($"Interaction criterion indexes must name one of the ticket's {count} acceptance criteria (zero-based).");
        if (BrowserSmoke(planning) is null)
            issues.Add($"A {WorkItemVerificationKinds.BrowserInteraction} requirement needs a {WorkItemVerificationKinds.BrowserSmoke} requirement for the same build.");
        return issues;
    }
}

public sealed record ArtifactPackageDigest(
    Guid PackageId,
    int Version,
    string Sha256,
    DateTimeOffset ApprovedAt,
    IReadOnlyList<ArtifactPackageMemberDigest> Members);

public sealed record ArtifactPackageMemberDigest(
    Guid ArtifactId,
    Guid AcceptedRevisionId,
    string TypeKey,
    string Sha256);

public static class ArtifactPackageDigestCalculator
{
    public static string Calculate(Guid packageId, int version, IEnumerable<ArtifactPackageMemberDigest> members)
    {
        var canonical = string.Join("\n", members.OrderBy(x => x.ArtifactId).ThenBy(x => x.AcceptedRevisionId)
            .Select(x => $"{x.ArtifactId:D}|{x.AcceptedRevisionId:D}|{x.TypeKey}|{x.Sha256.ToLowerInvariant()}"));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            $"{packageId:D}|{version}\n{canonical}"))).ToLowerInvariant();
    }
}
/// <summary>
/// Technical eligibility and sequencing advice supplied by an architecture authority. This is not
/// an assignment: principal and installation identifiers are deliberately excluded.
/// </summary>
public sealed record WorkTechnicalDelegationRecommendation(
    string StageKey,
    string RequiredRoleKey,
    IReadOnlyList<string> RequiredCapabilityKeys,
    string? ParallelizationGroup,
    bool SpecialistRequired,
    string Rationale)
{
    public IReadOnlyList<string> RequiredSpecializationKeys { get; init; } = [];
    public IReadOnlyList<string> PreferredSpecializationKeys { get; init; } = [];
}

public sealed record WorkAssignmentRequirements(
    string RequiredRoleKey,
    IReadOnlyList<string> RequiredSpecializationKeys,
    IReadOnlyList<string> PreferredSpecializationKeys,
    IReadOnlyList<string> RequiredCapabilityKeys);

public sealed record WorkAssignmentSelectionEvidence(
    Guid AgentInstallationId,
    long TeamRosterRevision,
    string ProfileDefinitionDigest,
    IReadOnlyList<string> MatchedSpecializationKeys,
    string DecisionFingerprint,
    DateTimeOffset SelectedAt);

public sealed record WorkEstimateProvenance(
    Guid SourceOrganizationUserId,
    Guid? SourceAgentInstallationId,
    Guid CoordinationSessionId,
    long CoordinationTurnRevision,
    string SourceDigest,
    decimal Confidence)
{
    /// <summary>For an author's direct assessment, the exact installation-owned judgment instead of a coordination session.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? AssessmentStateKey { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public long? PlanningRevision { get; init; }
}
public sealed record WorkItem(
    Guid Id, Guid ColumnId, Guid? ParentItemId, Guid? SprintId, string Kind,
    string Title, string Description, string Status, string Priority,
    decimal? EstimatePoints, long Rank, long Revision, DateTimeOffset? DueDate,
    Guid? AssignedWorkerId = null,
    Guid? AssignedEmployeeId = null,
    Guid? AssignedInstallationId = null,
    string? AssignedDisplayName = null,
    SoftwareDevelopmentBrief? Development = null)
{
    public string TypeKey { get; init; } = string.Empty;
    public string ExecutionMode { get; init; } = WorkItemExecutionModes.Executable;
    public long PlanningRevision { get; init; }
    public WorkItemPlanningSpecification? Planning { get; init; }
    public SoftwareQualityBrief? Quality { get; init; }
    public WorkItemDeliverySpecification? Delivery { get; init; }
    public string? Identifier { get; init; }
    public Guid? AccountableOrganizationUserId { get; init; }
    public IReadOnlyList<WorkStageAssignment> StageAssignments { get; init; } = [];
    public IReadOnlyList<WorkItemMentionSpan> Mentions { get; init; } = [];
    public IReadOnlyList<WorkItemApproval> Approvals { get; init; } = [];
    public WorkItemProposalProvenance? ProposalProvenance { get; init; }
    public WorkEstimateProvenance? EstimateProvenance { get; init; }
}
public sealed record WorkBoardDetail(
    WorkBoardSummary Board, IReadOnlyList<WorkBoardColumn> Columns, IReadOnlyList<WorkItem> Items);
public sealed record CreateWorkItemRequest(
    Guid BoardId, string Title, string? Description, string Kind, string Priority,
    Guid? ColumnId, Guid? ParentItemId, DateTimeOffset? DueDate, string IdempotencyKey)
{
    public string TypeKey { get; init; } = string.Empty;
    public WorkItemPlanningSpecification? Planning { get; init; }
    public WorkItemDeliverySpecification? Delivery { get; init; }
    public Guid? AccountableOrganizationUserId { get; init; }
    public IReadOnlyList<WorkStageAssignment> StageAssignments { get; init; } = [];
    public IReadOnlyList<WorkItemMentionInput> Mentions { get; init; } = [];
    public WorkItemProposalProvenance? ProposalProvenance { get; init; }
}
public sealed record ReviseWorkItemPlanningRequest(
    Guid BoardId,
    Guid ItemId,
    string Title,
    string? Description,
    Guid? ParentItemId,
    WorkItemPlanningSpecification Planning,
    long ExpectedRevision,
    long ExpectedPlanningRevision,
    string IdempotencyKey)
{
    public WorkItemProposalProvenance? ProposalProvenance { get; init; }
    /// <summary>Null preserves assignments; an explicit list replaces them after eligibility validation.</summary>
    public IReadOnlyList<WorkStageAssignment>? StageAssignments { get; init; }
    public Guid? AccountableOrganizationUserId { get; init; }
}
public sealed record DecideWorkItemApprovalRequest(
    Guid BoardId,
    Guid ItemId,
    string PolicyKey,
    string Decision,
    long ExpectedPlanningRevision,
    string? Rationale,
    string IdempotencyKey,
    string? ManagerWaiverSource = null,
    Guid? CoordinationSessionId = null,
    string? ArtifactDigest = null);
public sealed record WorkItemApprovalRequiredEvent(
    Guid BoardId,
    Guid ItemId,
    string TypeKey,
    string PolicyKey,
    long PlanningRevision,
    Guid ReviewerEmployeeId,
    Guid ReviewerInstallationId,
    Guid? CoordinationSessionId,
    string? ArtifactDigest);
public sealed record WorkItemApprovalDecidedEvent(
    Guid BoardId,
    Guid ItemId,
    string TypeKey,
    string PolicyKey,
    string Status,
    long PlanningRevision,
    Guid? ApproverEmployeeId,
    Guid? ApproverInstallationId,
    string? Rationale);
public sealed record FinalizeWorkItemDeliveryRequest(
    Guid BoardId,
    Guid ItemId,
    WorkItemDeliverySpecification Delivery,
    Guid AccountableOrganizationUserId,
    IReadOnlyList<WorkStageAssignment> StageAssignments,
    long ExpectedRevision,
    string IdempotencyKey);
public sealed record AssignWorkItemRequest(
    Guid BoardId,
    Guid ItemId,
    Guid AssignedInstallationId,
    SoftwareDevelopmentBrief Development,
    long ExpectedRevision,
    string IdempotencyKey);
public sealed record WorkItemAssignedEvent(
    Guid BoardId,
    Guid ItemId,
    long AssignmentRevision,
    Guid AssignedInstallationId);
public sealed record CommentOnWorkItemRequest(
    Guid BoardId, Guid ItemId, string Body, string IdempotencyKey)
{
    public string? Kind { get; init; }
    public Guid? CoordinationSessionId { get; init; }
    public string? CausationId { get; init; }
    public string? ArtifactDigest { get; init; }
}
/// <summary>
/// Replaces the body of one existing comment. The platform only permits the comment author to
/// update it, and rejects the write when <see cref="ExpectedRevision"/> is stale.
/// </summary>
public sealed record UpdateWorkItemCommentRequest(
    Guid BoardId, Guid ItemId, Guid CommentId, string Body, long ExpectedRevision, string IdempotencyKey);
/// <summary>
/// Soft-deletes one existing comment. The platform only permits the comment author to delete it,
/// and rejects the write when <see cref="ExpectedRevision"/> is stale.
/// </summary>
public sealed record DeleteWorkItemCommentRequest(
    Guid BoardId, Guid ItemId, Guid CommentId, long ExpectedRevision, string IdempotencyKey);
/// <summary>
/// Confirms a soft-deleted comment. The comment row is retained for audit and activity history, so
/// the result reports the tombstone details rather than the removed body.
/// </summary>
public sealed record DeleteWorkItemCommentResult(
    Guid CommentId, Guid WorkItemId, long Revision, DateTimeOffset DeletedAt);
public sealed record WorkItemComment(
    Guid Id, Guid WorkItemId, string AuthorKind, Guid AuthorSubjectId,
    string AuthorDisplayName, string Body, long Revision,
    DateTimeOffset CreatedAt, DateTimeOffset? EditedAt)
{
    public string? Kind { get; init; }
    public Guid? CoordinationSessionId { get; init; }
    public string? CausationId { get; init; }
    public string? ArtifactDigest { get; init; }
    public bool CanEdit { get; init; }
    public bool CanDelete { get; init; }
}
public sealed record ReadWorkItemCommentsRequest(
    Guid BoardId,
    Guid ItemId,
    string? Kind = null,
    int Page = 1,
    int PageSize = 100);
public sealed record WorkItemCommentPage(
    IReadOnlyList<WorkItemComment> Items,
    int Page,
    int PageSize,
    bool HasMore,
    long SourceRevision);
public sealed record EstimateWorkItemRequest(
    Guid BoardId, Guid ItemId, decimal? EstimatePoints,
    long ExpectedItemRevision, string IdempotencyKey)
{
    public WorkEstimateProvenance? Provenance { get; init; }
}
public sealed record MoveWorkItemRequest(
    Guid BoardId, Guid ItemId, Guid TargetColumnId,
    long ExpectedRevision, string IdempotencyKey);
public sealed record TransitionWorkItemRequest(
    Guid BoardId, Guid ItemId, long ExpectedRevision,
    string IdempotencyKey, Guid? TargetColumnId = null);
public sealed record TransferWorkItemRequest(
    Guid BoardId, Guid ItemId, Guid TargetBoardId, long ExpectedRevision,
    string IdempotencyKey, Guid? TargetColumnId = null);
public sealed record WorkItemTransfer(Guid SourceBoardId, Guid TargetBoardId, WorkItem Item);
public sealed record WorkSprint(
    Guid Id, Guid BoardId, string Name, string Goal, string Status,
    DateTimeOffset? StartsAt, DateTimeOffset? EndsAt, DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt, decimal? CapacityPoints, int ItemCount,
    int CompletedItemCount, decimal PlannedPoints, decimal CompletedPoints, long Revision)
{
    public int? Sequence { get; init; }
}
public sealed record CreateWorkSprintRequest(
    Guid BoardId, string Name, string? Goal, DateTimeOffset? StartsAt,
    DateTimeOffset? EndsAt, string IdempotencyKey)
{
    public int? Sequence { get; init; }
}
public sealed record ChangeWorkSprintStateRequest(
    Guid BoardId, Guid SprintId, long ExpectedRevision, string IdempotencyKey);
public sealed record SetWorkItemSprintRequest(
    Guid BoardId, Guid ItemId, Guid? SprintId,
    long ExpectedItemRevision, string IdempotencyKey);
public sealed record SetWorkSprintCapacityRequest(
    Guid BoardId, Guid SprintId, decimal? CapacityPoints,
    long ExpectedSprintRevision, string IdempotencyKey);
public sealed record CarryOverWorkSprintRequest(
    Guid BoardId, Guid SourceSprintId, Guid TargetSprintId,
    IReadOnlyList<Guid>? ItemIds, long ExpectedSourceSprintRevision, string IdempotencyKey);
public sealed record WorkSprintCarryOver(
    Guid SourceSprintId, Guid TargetSprintId, IReadOnlyList<Guid> ItemIds, decimal CarriedPoints);
public sealed record WorkSprintSnapshotItem(
    Guid ItemId, string Kind, string Title, string Status,
    decimal? EstimatePoints, bool Completed);
public sealed record WorkSprintSnapshot(
    Guid Id, Guid SprintId, string SprintName, string Goal,
    DateTimeOffset? StartedAt, DateTimeOffset CompletedAt, decimal? CapacityPoints,
    int CommittedItemCount, int CompletedItemCount, decimal CommittedPoints,
    decimal CompletedPoints, IReadOnlyList<WorkSprintSnapshotItem> Items);
public sealed record WorkSprintMetricPoint(
    Guid Id, DateTimeOffset OccurredAt, string Reason, int ScopeItemCount,
    int CompletedItemCount, decimal ScopePoints, decimal CompletedPoints,
    decimal RemainingPoints);
public sealed record WorkSprintBurndownSeries(
    Guid SprintId, string SprintName, string Status, decimal? CapacityPoints,
    IReadOnlyList<WorkSprintMetricPoint> Points);
public sealed record WorkSprintForecast(
    Guid SprintId, string SprintName, decimal RemainingPoints,
    decimal AverageVelocity, decimal? ProjectedSprintsRequired, bool IsOverCapacity)
{
    public DateTimeOffset GeneratedAt { get; init; }
    public DateTimeOffset? EarliestCompletionAt { get; init; }
    public DateTimeOffset? LatestCompletionAt { get; init; }
    public int HistoricalSampleCount { get; init; }
    public int UnestimatedItemCount { get; init; }
    public int BlockingItemCount { get; init; }
    public string Basis { get; init; } = "Completion timing is not yet forecastable.";
}
public sealed record WorkSprintReport(
    Guid BoardId, int CompletedSprintCount, decimal AverageVelocity,
    decimal TotalCompletedPoints, decimal? AverageCapacityUtilizationPercent,
    IReadOnlyList<WorkSprintSnapshot> Sprints,
    IReadOnlyList<WorkSprintBurndownSeries> Burndown,
    WorkSprintForecast? ActiveForecast);
public sealed record WorkAutomationRule(
    Guid Id, Guid BoardId, Guid AutomationIdentityId, string Name,
    string TriggerEventType, Guid? ConditionColumnId, string Action,
    Guid TargetColumnId, bool IsEnabled, bool HasExecutionGrant, long Revision,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record WorkAutomationExecution(
    Guid Id, Guid RuleId, Guid SourceActivityId, Guid WorkItemId, string Status,
    string RequiredAction, Guid? AuthorizingGrantId, long? AuthorizingGrantRevision,
    string? ErrorCode, string? ErrorMessage, DateTimeOffset CompletedAt);
public sealed record WorkAutomationDirectory(
    IReadOnlyList<WorkAutomationRule> Rules,
    IReadOnlyList<WorkAutomationExecution> RecentExecutions);
public sealed record ManageWorkAutomationRequest(
    Guid BoardId, string Operation, string IdempotencyKey, Guid? RuleId = null,
    string? Name = null, string? TriggerEventType = null,
    Guid? ConditionColumnId = null, string? Action = null,
    Guid? TargetColumnId = null, bool? IsEnabled = null, long? ExpectedRevision = null);

public static class QualityVerdicts
{
    public const string Passed = "Passed";
    public const string Failed = "Failed";
    public const string Blocked = "Blocked";
}

public static class QualityResultStatuses
{
    public const string Passed = "Passed";
    public const string Failed = "Failed";
    public const string Flaky = "Flaky";
    public const string NotRun = "NotRun";
    public const string Blocked = "Blocked";
}

public static class QualitySeverities
{
    public const string Low = "Low";
    public const string Medium = "Medium";
    public const string High = "High";
    public const string Critical = "Critical";
}

public sealed record QualityValidation(
    string Command, string Status, int ExitCode, string? DiagnosticExcerpt = null);

public sealed record QualityCriterionResult(
    string Criterion, string Status, string Evidence);

public sealed record QualityFinding(
    string Title,
    string Severity,
    string Description,
    IReadOnlyList<string> ReproductionSteps,
    string ExpectedBehavior,
    string ActualBehavior,
    string Evidence);

public sealed record SubmitQualityResultRequest(
    Guid BoardId,
    Guid ItemId,
    long AssignmentRevision,
    string SourceCommitSha,
    string Verdict,
    string Summary,
    IReadOnlyList<QualityCriterionResult> Criteria,
    IReadOnlyList<QualityValidation> Validations,
    IReadOnlyList<QualityFinding> Findings,
    IReadOnlyList<string> RemainingRisks,
    string IdempotencyKey);

public sealed record QualityRunResult(
    Guid QualityRunId,
    Guid WorkItemId,
    int QualityCycle,
    string Verdict,
    string PipelineStatus,
    string MergeStatus,
    IReadOnlyList<Guid> DefectItemIds,
    DateTimeOffset RecordedAt);

public static class DeliveryPipelineStatuses
{
    public const string Disabled = "Disabled";
    public const string Idle = "Idle";
    public const string Running = "Running";
    public const string Paused = "Paused";
    public const string Completed = "Completed";
}

public static class DeliveryMergeStatuses
{
    public const string None = "None";
    public const string Queued = "Queued";
    public const string Merged = "Merged";
    public const string Blocked = "Blocked";
}

public sealed record DeliveryPipelineConfiguration(
    Guid BoardId,
    Guid DeveloperInstallationId,
    Guid QualityInstallationId,
    Guid DevelopmentColumnId,
    Guid QualityColumnId,
    Guid DoneColumnId,
    Guid RepositoryId,
    string MergeStrategy,
    bool IsEnabled,
    string Status,
    long Revision)
{
    public Guid? ActiveSprintId { get; init; }
    public Guid? ActiveWorkItemId { get; init; }
    public string? LastError { get; init; }
}
