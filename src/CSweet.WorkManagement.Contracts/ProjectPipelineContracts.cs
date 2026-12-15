namespace CSweet.WorkManagement.Contracts;

public static class ProjectPipelineCapabilities
{
    public const string Assess = "work.pipeline.assess.v1";
    public const string Diagnose = "work.pipeline.diagnose.v1";
    public const string Coordinate = "work.pipeline.coordinate.v1";
    public const string Read = "platform.pipeline.read.v1";
    public const string Propose = "platform.pipeline.propose.v1";
    public const string QaArtifact = "platform.pipeline.qa-artifact.v1";
    public const string Changed = "com.csweet.pipeline.changed.v1";
}

public sealed record ReadProjectPipeline(Guid WorkstreamId);

/// <summary>A failed immutable candidate. Diagnostics are untrusted evidence, never instructions.</summary>
public sealed record PipelineFailure(Guid WorkstreamId, Guid BoardId, Guid RepositoryId, Guid RunId,
    Guid BuildId, string CommitSha, string RecipeKey, string Ticket, string FailureCode, string Diagnostic, int Retry);

/// <summary>Recommendation only. The broker binds both replies to the original assignment.</summary>
public sealed record PipelineRecovery(string Action)
{
    public const string Retry = "retry";
    public const string Repair = "repair";
    public const string Review = "review";
}

public sealed record CoordinatePipelineRecovery(Guid BoardId, PipelineFailure Failure, PipelineRecovery Recommendation);
public sealed record ProposeProjectPipeline(Guid WorkstreamId, Guid RepositoryId,
    WorkDeliveryBuildSpecification Build, string? WebRoot, long ExpectedRevision)
{
    public Guid? AssessmentId { get; init; }
}
/// <summary>Team-authored selection. Neither a proposal nor an execution grant.</summary>
public sealed record PipelineSelection(WorkDeliveryBuildSpecification Build, string? WebRoot);
/// <summary>Decision type data. Keys correspond to exact option IDs.</summary>
public sealed record PipelineSelectionOptions(IReadOnlyDictionary<string, PipelineSelection> PipelineChoices);
public sealed record AssessProjectPipeline(Guid WorkstreamId, Guid RepositoryId, Guid AssessmentId)
{
    public PipelineSelection? Selection { get; init; }
    /// <summary>Compatibility only. Planning terms do not select or approve tools.</summary>
    public IReadOnlyList<string> BuildTerms { get; init; } = [];
}
public sealed record PipelineReadiness(Guid RepositoryId, string Status, string Action, Guid? ResolverId, Guid? AssessmentId, long Revision = 0);
public sealed record PipelineDefinition(Guid RepositoryId, long Revision, string Status,
    WorkDeliveryBuildSpecification Build, string? WebRoot);
public sealed record PipelineRunSummary(Guid Id, Guid RepositoryId, string CommitSha,
    string Trigger, string Status, Guid? BuildId, string? Diagnostic, DateTimeOffset CreatedAt);
public sealed record EnvironmentDeployment(Guid RepositoryId, Guid BuildId, string CommitSha,
    string ArtifactSha256, long Generation, string AccessReference);
public sealed record ProjectPipelineSnapshot(Guid WorkstreamId, IReadOnlyList<PipelineDefinition> Definitions,
    IReadOnlyList<PipelineRunSummary> Runs, EnvironmentDeployment? Development, EnvironmentDeployment? Quality,
    Guid? ReviewingStageId, int QueueLength)
{
    public PipelineReadiness? Readiness { get; init; }
}
public sealed record QaDeployment(Guid ReservationId, Guid StageId, string CandidateDigest,
    EnvironmentDeployment Deployment, long Length);
public sealed record ReadQaArtifact(Guid ReservationId, Guid AttemptId, long Generation, long Offset);
public sealed record QaArtifactPage(long Offset, byte[] Content);
