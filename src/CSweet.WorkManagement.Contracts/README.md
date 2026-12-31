# C-Sweet Work Management Contracts

Version 5.36.0 adds a proposal review to `ReconcileWorkOutcomesRequest`. Submit the review with empty `Changes` and check the returned `ReviewedProposalDigest` before publication. Existing coverage changes keep their wire format.

Version 5.35.0 lets an employee withdraw its own pending decision through `DecisionCapabilityNames.RequestV1` with a `WithdrawDecisionRequest`. The host returns a cancelled record and emits `DecisionWithdrawnV1`. Replaying the same revision and reason is safe. Withdrawal never records an answer or approves work.

Version 5.34.0 adds project requirement pages, scoped coverage reconciliation, evidence references and decision policies. Existing capabilities keep their contracts.

Version 5.33.0 adds scoped stage reads and WorkOperationFacts to the recovery contract. Supply StageExecutionId together with the task or delivery execution id. A receipt describes the observed operation. Current authorization is still required for every action.

Version 5.32.0 adds optional WorkExecutionAssignment.ResultContract and WorkSchema v1. Use CheckDefinition before publication and Check on a value. Empty definitions retain generic JSON compatibility. Allowed types are object, array, string, number, integer, boolean and null. Declare properties, required names, boolean additionalProperties, items, minItems, maxItems, minLength, maxLength, minimum, maximum and scalar enum as appropriate. Only title and description are annotations. Set x-csweet-proof to true on a required string or list for nonblank evidence. Document access and independent provenance require current host verification. Limits are 64 KiB per definition, 1 MiB per value, depth 24, 256 fields per object and 4096 entries per array.

Version 5.31.0 adds the optional `ReturnCriteria` field to `ControlWorkDeliveryPlanRequest`. The `return-review-criteria` action lets the assigned manager move misplaced checks back to linked open issues at a stopped document review. It preserves the document, review history and independent review obligation.

Version 5.29.0 adds optional archive paging to `work.delivery.evidence.read.v1`. Set `ArchiveOffset` to zero for the first page. Advance by the actual byte count until `ArchiveLength` is reached. Verify the candidate, commit, offsets, total length and full archive SHA-256 before use. Omitting the offset keeps the original behavior.

Version 5.28.0 adds optional planning evidence to `work.flow-metrics.read.v1`. Set `ReadWorkFlowMetricsRequest.IncludePlanning` and check `WorkFlowMetricsReport.Planning` for availability. A board manager can include a `WorkPlanningIncrement` under `boardIncrement` in a coordination request to distinguish provisional preparation. Missing history and unpriced calls stay explicit. No planning policy or execution permission is implied.

When invited to defer a provisional request, a collaborator may reply with a final `WorkPlanningDeferral` artifact. Copy the increment key and request revision. The caller validates the binding. Deferred sessions contribute to usage and are counted separately from draft turnaround. Earlier unpublished returns may still contain reusable work.

Version 5.27.0 adds optional manager gate review data, evidence-bound progress reporting and approved gate selection for retained projects. Existing gate reads remain compatible.

Version 5.26.0 adds `AdvanceWorkstreamLifecycleRequest` and `EvaluatedBuildMilestone`. A manager requests one phase transition with exact project and gate revisions. `WorkstreamGateSummary.HasInitialSubmission` defaults to false for older hosts.

Version 5.26.0 shares strict v1 declaration parsing, inventory and software identity checks
through `RepositoryPipelineRules`. The caller supplies bounded repository inputs.
Validation is independent of project approval and execution permissions.

Version 5.22.0 adds optional `ToolchainRecipeDefinition.ProjectRequirements` and
`ProjectPipelineSnapshot.PlannedBuild`. Match the selected provider, definition, recipe and target
against the eligible catalog. Requirements are planning data and confer no execution authority.

Version 5.20.0 adds scoped build diagnosis and delivery coordination for a failed QA candidate.
The builder recommends a response and the board manager confirms it. Headquarters rechecks the
pending reservation, policy and retry budget before acting. Neither callback grants QA approval.
Use `PipelineSelectionOptions` as decision type data, keyed by the matching decision option ID.
Only a decided option identifies a choice. The platform still verifies current grants and certification.

Version 5.17.0 adds pipeline readiness, assessment and verification surfaces.

Version 5.16.1 adds atomic planning revisions and retirement of dependent work.

Version 5.11.0 adds optional `PersonalTodoDependency` references to waits and defer commands. The platform reconciles authorized current resource state without relying on notification delivery or wait-message wording. Existing waits remain readable.

Version 5.10.0 adds source-bound owner contributions, current operation recovery facts and an optional public collaboration-tracking purpose. Existing commands and records remain readable.

Version 5.8.0 adds source-bound issue cases, durable commissions, explicit evidence relationships, recurrence history and shared structural validation. Existing payloads remain compatible through optional fields.

Version 5.7.0 adds exact planning-input reconciliation, attributable effort assessments, actionable readiness owners, multi-source corrective bindings, and evidence-bound final-product completion. The package remains compatible with existing payloads through optional fields.

Version 5.6.0 adds the browser-scenarios receipt (`WorkItemVerificationKinds.BrowserScenariosReceiptCommand`, `WorkItemVerifications.IsBrowserScenariosReceipt`, `ScenarioRecords`) that the author of a `browser-interaction` ticket must carry. Version 5.5.0 adds the `browser-interaction` verification kind with `WorkItemVerificationRequirement.CriterionIndexes` (the acceptance criteria that need live interaction evidence), `WorkItemVerifications.ValidatePlanning(planning)`, and `WorkExecutionDiagnostics` (`decision-required:v1`, `agent-defect:v1`) for routing Blocked outcomes. Version 5.4.0 adds `WorkItemPlanningSpecification.Verifications`: evidence a ticket's candidate must carry, declared once by planning. Version 5.3.0 adds declared ticket workflows alongside integration-conflict author rework and changed-target re-review to new hierarchical workflows.
Version 4.0.0 replaces the parallel execution APIs with one scope-aware
`WorkExecutionAssignment` and the `work.execution.run` capability. Task assignments
retain sprint authority; aggregate reviews retain delivery-plan authority. Upgrade
the platform, SDK and executing agents together. Old execution envelopes are not
translated or accepted as the new capability.

Version 3.29.0 added `WorkArtifactDelivery`: canonical exact-document author output
and validated legacy-compatible reads. `ToOutput()` fixes wire names independently
of serializer settings; `TryRead()` supports persisted PascalCase and rejects
malformed identities, invalid SHA-256 digests and ambiguous duplicate fields.

Version 3.13 adds generic, profile-driven Workstreams, portfolio supervision, authority envelopes,
milestone gates, correlated decisions, structured review findings, authenticated work context, and
generic delivery-evidence capability and event names. Domain-specific project types remain in
separate vertical contract packages.

Version 3.11 adds platform-owned work-item types and board profiles, planning revisions, reusable
approval policies, proposal provenance, and architecture-review events. Version 3.9 adds technical delegation recommendations, correlated work-item comments, and public
orchestration read/retry contracts. Version 3.6 adds repository-independent work-item planning specifications and idempotent delivery finalization.

Canonical capability names and wire DTOs shared by the C-Sweet platform broker and
`CSweet.Agent.SDK`.

This package intentionally has no dependency on platform domain, persistence, authorization, or
agent runtime assemblies.

Version 3.5 includes durable in-progress waiting for personal work. Version 3.4 added sequenced
Backlog activation, while version 3.3 introduced personal queues and structured, field-scoped
work-item mention spans in the shared agent/platform protocol.

Version 3.16.0 adds optional validated assignment replacement to planning revisions, allowing existing backlog tickets to acquire an owner as staffing arrives. Omitted assignment data preserves existing ownership.

Version 3.17.0 adds AllowedOutcomeCodes to canonical execution input, so agents can select outcomes supported by their immutable stage policy. Older payloads deserialize with an empty list.

Version 3.18.0 adds the canonical orchestration approval decision capability for authorized agent board managers.

Version 3.21.0 adds optional LatestOutcome to orchestration stage reads for delivery review. Older responses omit it.

Forecast-driven planning exposes additive completion ranges, elapsed-history sample counts, unestimated and blocked item counts, generation time and basis through `WorkSprintForecast`. Missing dates never prevent planning. Forecasts do not grant spending, acceptance or release authority.

## Document handoffs

Publish mandatory content and any required layout in the ticket requirements, constraints and acceptance criteria before assigning work. Include any referenced specification as an accessible, versioned input. Review the exact delivered revision against that request. A role's preferred outline is optional.

If the author cannot produce a valid draft after local correction and nothing was published, it may request another attempt by returning the following fields on the current stage and attempt. The summary is free text in any language.

```json
{"disposition":"Blocked","outcomeCode":"blocked","summary":"La propuesta quedó vacía.","diagnostics":["draft-correction-required:v1"],"output":{},"evidence":[]}
```

Use this signal only for an author's own correctable draft. Report missing evidence, permissions, independent review findings and human decisions separately. Managers check the current assignment, ownership, prior requests and retry budget. No particular SDK or wording is required.
