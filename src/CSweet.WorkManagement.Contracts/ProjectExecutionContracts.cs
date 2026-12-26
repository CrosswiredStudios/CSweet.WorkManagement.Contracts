namespace CSweet.WorkManagement.Contracts;

/// <summary>Repository-owned declaration. Exactly one of Execution or the legacy Build is required.</summary>
public sealed record RepositoryExecution(string Path = ".csweet/pipeline.json", int Version = 1)
{
    public Guid? EnvironmentId { get; init; }
    public long? Generation { get; init; }
}
public sealed record ProjectStep(string Id, string[] Argv, int TimeoutSeconds = 30);
public sealed record ProjectOutput(string Id, string Kind, string Path);
public sealed record ProjectDeclaration(int Version, ProjectStep[] Steps, ProjectOutput[] Outputs)
{
    public SoftwareItem[] Software { get; init; } = [];
    public ProjectEnvironment? Environment { get; init; }
    /// <summary>A named, fixed platform recipe. Cannot be combined with arbitrary steps.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? ManagedBuild { get; init; }
}
public sealed record ProjectEnvironment(string Os, string Architecture, ProjectResources Resources)
{
    /// <summary>An approved compute image. Omit when using an explicitly bound guest.</summary>
    public string? TemplateId { get; init; }
    public int LifetimeSeconds { get; init; } = 600;
}
public sealed record ProjectResources(int CpuCount, int MemoryMiB, int DiskMiB);

/// <summary>Content identity is immutable. DependencyPath explains why the item was requested.</summary>
public sealed record SoftwareItem(string Kind, string Name, string Version, string Source,
    string Integrity, string Purpose, string? DependencyPath = null);
public sealed record SoftwareReview(Guid Id, SoftwareItem Item, string State, long Revision,
    Guid Requester, Guid? Reviewer, Guid? DecidedBy, string? Reason, DateTimeOffset UpdatedAt,
    Guid? OperationId, long PolicyRevision);
public sealed record SoftwareChoice(Guid Id, long Revision);
public sealed record SoftwareDecision(SoftwareChoice[] Items, string Action, string Reason);
public sealed record SoftwareRequest(Guid WorkstreamId)
{
    public SoftwareItem[]? Propose { get; init; }
    public SoftwareDecision? Decide { get; init; }
    public Guid? ItemId { get; init; }
    public Guid? After { get; init; }
}
public sealed record SoftwarePage(SoftwareReview[] Items, Guid? Next);
public sealed record SoftwareDelegation(long Revision, Guid? InstallationId,
    bool Tools, bool Libraries, bool OwnRequests, DateTimeOffset? ExpiresAt);
public sealed record SoftwareReviewer(Guid InstallationId, string Name);
public sealed record SoftwareQueue(SoftwareDelegation Policy, SoftwareReviewer[] Candidates, SoftwarePage Reviews);
