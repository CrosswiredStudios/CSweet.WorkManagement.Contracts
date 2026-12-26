using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSweet.WorkManagement.Contracts;

/// <summary>Pure v1 repository checks. A valid declaration grants no software, compute or publication access.</summary>
public static class RepositoryPipelineRules
{
    public const string OfficeNodeStatic = "office-node-static-v1";
    public const int MaximumDeclarationBytes = 262144;
    public const int MaximumLockfileBytes = 4194304;
    private static readonly JsonSerializerOptions Schema = new(JsonSerializerDefaults.Web)
    {
        MaxDepth = 12, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        PropertyNameCaseInsensitive = false, NumberHandling = JsonNumberHandling.Strict
    };

    public static bool ValidPath(string? path) => !string.IsNullOrWhiteSpace(path) && path.Length <= 1024 &&
        !path.Any(char.IsControl) && !path.Contains('\\') && !path.Contains(':') && !path.Contains('%') &&
        !path.Contains('?') && !path.Contains('#') &&
        path.Split('/').All(part => part.Length > 0 && part is not "." and not "..");

    private static bool Identifier(string? value) => value is { Length: > 0 and <= 64 } &&
        value[0] is >= 'a' and <= 'z' && value.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-');

    // The contracts target .NET 8, which does not yet expose AllowDuplicateProperties.
    private static void CheckKeys(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Array)
            foreach (var child in value.EnumerateArray()) CheckKeys(child);
        if (value.ValueKind != JsonValueKind.Object) return;
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in value.EnumerateObject())
        {
            if (!names.Add(field.Name)) throw new JsonException("Duplicate property.");
            CheckKeys(field.Value);
        }
    }

    public static ProjectDeclaration Parse(byte[] json)
    {
        if (json.Length is 0 or > MaximumDeclarationBytes) throw new InvalidDataException("Pipeline declaration exceeds 256 KiB or is empty.");
        using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 12 });
        CheckKeys(document.RootElement);
        var plan = document.RootElement.Deserialize<ProjectDeclaration>(Schema);
        if (plan is not { Version: 1, Steps.Length: <= 32, Outputs.Length: <= 16, Software.Length: <= 2048 } ||
            plan.Steps.Length + plan.Outputs.Length == 0)
            throw new InvalidDataException("Expected pipeline version 1 with steps and outputs arrays.");
        if (plan.Environment is { } env && (string.IsNullOrWhiteSpace(env.Os) || string.IsNullOrWhiteSpace(env.Architecture)
            || env.LifetimeSeconds is <= 0 or > 86400 || env.TemplateId != null && !Identifier(env.TemplateId)
            || env.Resources is not { CpuCount: > 0 and <= 256, MemoryMiB: > 0 and <= 1048576, DiskMiB: > 0 and <= 4194304 }))
            throw new InvalidDataException("Invalid environment description.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        bool ValidId(string? id) => id is { Length: > 0 and <= 64 } &&
            id.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_') && ids.Add(id);
        foreach (var step in plan.Steps)
            if (step == null || !ValidId(step.Id) || step.Argv is not { Length: > 0 and <= 64 } ||
                step.Argv.Any(a => a == null || a.Length > 4096 || a.Contains((char)0)) ||
                string.IsNullOrWhiteSpace(step.Argv[0]) || step.TimeoutSeconds is <= 0 or > 30)
                throw new InvalidDataException("Invalid step id, argv or timeout.");
        foreach (var output in plan.Outputs)
            if (output == null || !ValidId(output.Id) || output.Kind is not ("static-site" or "file") ||
                !ValidPath(output.Path) && !(output.Kind == "static-site" && output.Path == "."))
                throw new InvalidDataException("Invalid output id, kind or path.");
        if (plan.Outputs.Count(o => o.Kind == "static-site") > 1)
            throw new InvalidDataException("Choose a single QA site.");
        if (plan.ManagedBuild != null && plan is not
            { ManagedBuild: OfficeNodeStatic, Steps.Length: 0, Software.Length: 0,
              Environment: { Os: "linux", TemplateId: not null },
              Outputs: [{ Kind: "static-site", Path: "dist" }] })
            throw new InvalidDataException("Use office-node-static-v1 with its Linux template, empty steps, no additional software and one static-site output at dist.");
        foreach (var item in plan.Software) Identity(item);
        return plan;
    }

    public static string Identity(SoftwareItem item)
    {
        if (item == null || item.Kind is not ("tool" or "library") ||
            new[] { item.Name, item.Version, item.Source, item.Integrity, item.Purpose }.Any(s =>
                string.IsNullOrWhiteSpace(s) || s.Length > 512 || s.Any(char.IsControl)) ||
            item.DependencyPath?.Length > 1024 || item.Version.IndexOfAny(['*', '<', '>', '^', '~', '|', ',', ' ']) >= 0 ||
            item.Version.Equals("latest", StringComparison.OrdinalIgnoreCase) ||
            !(item.Integrity.Length == 64 && item.Integrity.All(Uri.IsHexDigit) ||
              item.Integrity.StartsWith("sha512-", StringComparison.Ordinal) && item.Integrity.Length == 95 &&
              Convert.TryFromBase64String(item.Integrity[7..], new byte[64], out var n) && n == 64))
            throw new ArgumentException("Specify the kind, name, exact version, source, integrity and purpose of each item.");
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(item with { DependencyPath = null }))).ToLowerInvariant();
    }

    public static bool IsLockfile(string path) => path == "package-lock.json" ||
        path.EndsWith("/package-lock.json", StringComparison.Ordinal);

    /// <summary>Read only the supplied snapshot. The caller owns file confinement and size limits.</summary>
    public static SoftwareItem[] Inventory(ProjectDeclaration plan, IEnumerable<string> paths, Func<string, byte[]?> read)
    {
        var inventory = plan.Software.ToList();
        foreach (var item in plan.Software)
        {
            if (!item.Source.StartsWith("repo:", StringComparison.Ordinal)) continue;
            var path = item.Source[5..];
            if (!ValidPath(path) || read(path) is not { } input ||
                !string.Equals(Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant(), item.Integrity, StringComparison.Ordinal))
                throw new InvalidDataException("Repository software input missing or changed. Review " + path);
        }
        foreach (var step in plan.Steps)
        {
            var name = step.Argv[0];
            if (!plan.Software.Any(x => x.Kind == "tool" && (x.Name == name || x.Source == "guest:" + name)))
                throw new InvalidDataException($"Declare {name} with its exact software identity before running {step.Id}.");
        }
        foreach (var path in paths.Where(IsLockfile))
        {
            if (!ValidPath(path) || read(path) is not { } file) throw new InvalidDataException("Missing repository lockfile.");
            if (file.Length > MaximumLockfileBytes) throw new InvalidDataException("Lockfile exceeds 4 MiB.");
            using var doc = JsonDocument.Parse(file);
            CheckKeys(doc.RootElement);
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("packages", out var packages) || packages.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("Resolve package versions and integrity before approval.");
            foreach (var entry in packages.EnumerateObject())
            {
                if (entry.Name == "" || !entry.Name.Contains("node_modules/", StringComparison.Ordinal)) continue;
                var package = entry.Value;
                if (package.ValueKind != JsonValueKind.Object || !package.TryGetProperty("version", out var version) || !package.TryGetProperty("resolved", out var source)
                    || !package.TryGetProperty("integrity", out var integrity) || version.ValueKind != JsonValueKind.String ||
                    source.ValueKind != JsonValueKind.String || integrity.ValueKind != JsonValueKind.String)
                    throw new InvalidDataException("Unresolved dependency in " + path);
                var name = entry.Name[(entry.Name.LastIndexOf("node_modules/", StringComparison.Ordinal) + 13)..];
                inventory.Add(new("library", name, version.GetString()!, source.GetString()!, integrity.GetString()!,
                    "Project build", path + " / " + entry.Name));
                if (inventory.Count > 2048) throw new InvalidDataException("Software inventory exceeds 2048 items.");
            }
        }
        return inventory.DistinctBy(Identity).ToArray();
    }
}
