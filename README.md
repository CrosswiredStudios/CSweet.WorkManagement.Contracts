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

Version 5.16.1 adds atomic planning revisions and retirement of dependent work. [Release notes](releases/5.16.1.md)

Version 5.11.0 adds optional exact dependency references to personal-work waits and defer commands. Existing waits remain readable. See [release notes](releases/5.11.0.md).

Version 5.10.0 adds source-bound owner contributions, current operation recovery facts and an optional public collaboration-tracking purpose. Existing commands and records remain readable.

Version 5.8.0 adds source-bound issue cases, durable commissions, explicit evidence relationships, recurrence history and shared structural validation. Existing payloads remain compatible through optional fields.

Version 5.7.0 adds exact planning-input reconciliation, attributable effort assessments, actionable readiness owners, multi-source corrective bindings, and evidence-bound final-product completion. See [release notes](releases/5.7.0.md).

Version 5.6.0 adds the browser-scenarios receipt (`WorkItemVerificationKinds.BrowserScenariosReceiptCommand`, `WorkItemVerifications.IsBrowserScenariosReceipt`, `ScenarioRecords`) that the author of a `browser-interaction` ticket must carry. Version 5.5.0 adds live browser-interaction verification (`browser-interaction` with `CriterionIndexes`) and `WorkExecutionDiagnostics` for routing Blocked outcomes. Version 5.4.0 adds per-ticket verification requirements (`WorkItemPlanningSpecification.Verifications`). Version 5.3.0 defines ticket-owned workflows, declared predecessors, assigned execution steps and explicit source branch initialization. Delivery plans require fresh workflow tickets; the platform does not synthesize aggregate review stages or migrate legacy executions.
Version 4.0.0 replaces the parallel execution APIs with one scope-aware
`WorkExecutionAssignment` and the `work.execution.run` capability. Task assignments
retain sprint authority; aggregate reviews retain delivery-plan authority. Upgrade
the platform, SDK and executing agents together. Old execution envelopes are not
translated or accepted as the new capability.

Version 3.29.0 added `WorkArtifactDelivery`, the shared exact-document author output.
Use `ToOutput()` to write canonical `artifactId`, `revisionId`, `sha256` and
`remainingRisks` fields. `TryRead()` accepts existing PascalCase and mixed-case
persisted outcomes, validates nonempty identities and hexadecimal SHA-256 digests,
and rejects duplicate identity fields. Unknown metadata remains forward compatible.

Version 3.11 adds platform-owned work-item types and board profiles, planning revisions, reusable
approval policies, proposal provenance, and architecture-review events. Version 3.9 adds technical delegation recommendations, correlated work-item comments, and public
orchestration read/retry contracts for continuous agent collaboration. Version 3.7 adds grant-governed board metadata configuration through
`work.board.configure`, including optimistic concurrency and idempotency fields.

Version 3.5 adds durable in-progress waiting. The SDK can release a transient execution claim
while leaving the personal item in `Running`/Doing until an external event resumes it. Version 3.4
added sequenced personal work through `Backlog` and explicit activation. Personal items also expose
their non-secret correlation identifier.
The platform still enforces board, team, repository, item, and personal-board grants server-side.

`CSweet.WorkManagement.Contracts` is the dependency-light .NET wire contract shared by the
C-Sweet platform broker and `CSweet.Agent.SDK`.

It contains:

- canonical agent-facing `work.*` capability names;
- request and response records used by the typed work client and broker; and
- stable string constants for item kinds, priorities, automation operations, and triggers.

Keep platform domain entities, persistence types, authorization services, and SDK runtime code out
of this package. Adding or changing a wire member is a protocol change and should include
compatibility tests in both the SDK and platform repositories.

## Build and package

Run the packaging script from a Developer Command Prompt or PowerShell:

```powershell
.\Create-NuGetPackages.bat
```

Pass an optional package version and output root:

```powershell
.\Create-NuGetPackages.bat 1.0.1 C:\packages
```

Packages are written to `artifacts\packages\<version>` by default.

Version 3.21.0 adds typed personal development plans on the existing Epic → Story → Task hierarchy. Personal tickets expose kind, parent, plan root, execution phase, and acceptance criteria. CreatePersonalWorkPlanRequest submits the entire bounded backlog atomically; ReportPersonalWorkPlanTaskRequest carries revision-checked task progress and evidence. PersonalWorkPlanLink fits the existing planning specification without changing existing assignment fields or requiring a new hierarchy model.

ConfigureWorkDeliveryPlanRequest.TaskAssignments (3.29.0) optionally carries draft task staffing proposals. Proposals are advisory draft input; activation still requires authorized finalized task assignments and delivery metadata. Legacy requests deserialize with an empty proposal collection.

Forecast-driven planning exposes additive completion ranges, elapsed-history sample counts, unestimated and blocked item counts, generation time and basis through `WorkSprintForecast`. Missing dates never prevent planning. Forecasts do not grant spending, acceptance or release authority.


5.7.0 adds `WorkItemVerificationKinds.BrowserScenariosReceiptCommand` (`node .csweet/browser-scenarios.cjs <build> [--record <path.md>]...`), `ScenarioQueryParameter` (`csweet-scenarios`), `WorkItemVerifications.IsBrowserScenariosReceipt` and `ScenarioRecords`. The author of a `browser-interaction` ticket runs the shared scenario runner (CSweet.Agent.SDK 5.25.0) on the built output. The runner, not the page, judges each scenario check from its expected and observed values, and regenerates the measured section of every named observation record. The technical reviewer requires the receipt and QA repeats the same run independently.

5.5.0 adds `WorkItemVerificationKinds.BrowserInteraction` (`browser-interaction`). Its `CriterionIndexes` name, by zero-based index, the acceptance criteria that need live interaction evidence; criteria not named need none. `WorkItemVerifications.ValidatePlanning(planning)` also checks the indexes against the ticket's criteria and requires a browser-smoke requirement alongside. `WorkExecutionDiagnostics` holds the cross-agent tokens on Blocked outcomes: `decision-required:v1` (only a person can clear it) and `agent-defect:v1` (the agent's own processing failed; a retry of the same version is not expected to help).

5.4.0 adds `WorkItemVerificationRequirement`, `WorkItemVerificationKinds` (`browser-smoke`) and `WorkItemVerifications`. `WorkItemPlanningSpecification.Verifications` is `null` on tickets planned before 5.4.0 and an explicit list afterwards; an empty list means planning declared no special verification. The author, the technical reviewer and QA read this one declaration instead of inferring browser evidence from criteria text.

5.3.0 adds `WorkDeliveryCorrection`, `CoordinateWorkDeliveryCorrectionRequest`, plan correction state, and the manager-scoped `work.delivery.correction.coordinate.v1` capability. Correction handoffs are independent of sprint closure and incident presentation.

## Document handoffs

Publish mandatory content and any required layout in the ticket requirements, constraints and acceptance criteria before assigning work. Include any referenced specification as an accessible, versioned input. Review the exact delivered revision against that request. A role's preferred outline is optional.

If the author cannot produce a valid draft after local correction and nothing was published, it may request another attempt by returning the following fields on the current stage and attempt. The summary is free text in any language.

```json
{"disposition":"Blocked","outcomeCode":"blocked","summary":"La propuesta quedó vacía.","diagnostics":["draft-correction-required:v1"],"output":{},"evidence":[]}
```

Use this signal only for an author's own correctable draft. Report missing evidence, permissions, independent review findings and human decisions separately. Managers check the current assignment, ownership, prior requests and retry budget. No particular SDK or wording is required.
