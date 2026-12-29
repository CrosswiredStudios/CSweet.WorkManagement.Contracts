using System.Text;
using System.Text.Json;

namespace CSweet.WorkManagement.Contracts;

/// <summary>Provided by the host on a pinned task assignment. Never accepted as policy from the worker.</summary>
public sealed record WorkResultContract(string SchemaJson, int Version = WorkSchema.Version)
{
    public bool RequiresArtifactDelivery { get; init; }
    public const string RejectionCode = "execution.validation";

    public WorkContractError? CheckSubmission(WorkExecutionAssignment assignment, JsonElement? payload)
    {
        try
        {
            if (payload is { ValueKind: JsonValueKind.Object } json)
            {
                var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (json.EnumerateObject().Any(p => !keys.Add(p.Name)))
                    return new("result.duplicate", "result", "Remove duplicate fields.");
                if (json.Deserialize<WorkExecutionOutcomeV1>(Options) is { } outcome)
                    return Check(assignment, outcome);
            }
        }
        catch (JsonException) { }
        return new("result.format", "result", "Return the assigned execution outcome.");
    }

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public WorkContractError? Check(WorkExecutionAssignment assignment, WorkExecutionOutcomeV1 outcome)
    {
        if (Version != WorkSchema.Version) return new("schema.version", "output", "Upgrade the result reader.");
        if (outcome.StageExecutionId != assignment.StageExecutionId || outcome.AttemptId != assignment.AttemptId)
            return new("result.identity", "attemptId", "Use the current stage and attempt.");
        if (outcome.Disposition is WorkExecutionDispositions.Failed or WorkExecutionDispositions.Blocked) return null;
        if (outcome.Disposition != WorkExecutionDispositions.Completed)
            return new("result.disposition", "disposition", "Return a supported execution disposition.");
        // Temporary compute receipts have separate host validators and never close a stage.
        if (outcome.OutcomeCode is "awaiting-compute" or "awaiting-compute-preparation") return null;
        if (!assignment.PermittedOutcomes.Contains(outcome.OutcomeCode, StringComparer.Ordinal))
            return new("result.outcome", "outcomeCode", "Choose one of the permitted outcomes.");
        if (outcome.Evidence == null || outcome.Evidence.Any(e => e == null ||
            string.IsNullOrWhiteSpace(e.Kind) || string.IsNullOrWhiteSpace(e.Value)))
            return new("proof.empty", "evidence", "Supply a list of nonblank evidence entries.");
        if ((RequiresArtifactDelivery || outcome.OutcomeCode == "artifact-delivered") &&
            !WorkArtifactDelivery.TryRead(outcome.Output, out _))
            return new("proof.reference", "output", "Supply the exact document, revision and content digest.");
        return WorkSchema.Check(SchemaJson, outcome.Output);
    }
}

public sealed record WorkContractError(string Code, string Path, string Reason)
{
    public override string ToString() => $"{Code} at {Path}. {Reason}";
}

/// <summary>Bounded work-policy dialect. Empty definitions retain the v1 unconstrained payload shape.</summary>
public static class WorkSchema
{
    public const int Version = 1;
    public const int MaxSchemaBytes = 65_536;
    public const int MaxPayloadBytes = 1_048_576;
    private const int MaxDepth = 24;
    private const int MaxChildren = 4096;
    private const int MaxFields = 256;

    public static WorkContractError? CheckDefinition(string schema, string path = "output") =>
        Read(schema, path, null);

    public static WorkContractError? Check(string schema, JsonElement value, string path = "output") =>
        Read(schema, path, value);

    private static WorkContractError? Read(string text, string path, JsonElement? value)
    {
        if (string.IsNullOrWhiteSpace(text) || Encoding.UTF8.GetByteCount(text) > MaxSchemaBytes)
            return new("schema.size", path, "Provide a definition of at most 65536 UTF-8 bytes.");
        try
        {
            using var doc = JsonDocument.Parse(text, new() { MaxDepth = MaxDepth });
            var schema = doc.RootElement;
            var error = Inspect(schema, path) ?? Definition(schema, path);
            if (error != null || !value.HasValue) return error;
            var data = value.Value;
            if (data.ValueKind == JsonValueKind.Undefined)
                return new("value.missing", path, "Provide a JSON value.");
            if (Encoding.UTF8.GetByteCount(data.GetRawText()) > MaxPayloadBytes)
                return new("value.size", path, "Store large data in a document and supply references.");
            return Inspect(data, path) ?? Match(schema, data, path, false);
        }
        catch (JsonException) { return new("schema.json", path, "Provide valid JSON within the nesting limit."); }
        catch (InvalidOperationException) { return new("value.encoding", path, "Use valid JSON strings and numbers."); }
    }

    private static WorkContractError? Inspect(JsonElement node, string path, int depth = 0)
    {
        if (depth > MaxDepth) return new("value.depth", path, "Reduce nesting.");
        if (node.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in node.EnumerateObject())
            {
                if (p.Name.Length is 0 or > 256 || seen.Count >= MaxFields)
                    return new("value.fields", path, "Use at most 256 named fields of up to 256 characters each.");
                if (!seen.Add(p.Name)) return new("value.duplicate", path, "Remove duplicate keys.");
                if (Inspect(p.Value, path + "." + p.Name, depth + 1) is { } error) return error;
            }
        }
        else if (node.ValueKind == JsonValueKind.Array)
        {
            if (node.GetArrayLength() > MaxChildren) return new("value.items", path, "Use at most 4096 entries.");
            var i = 0;
            foreach (var child in node.EnumerateArray())
                if (Inspect(child, $"{path}[{i++}]", depth + 1) is { } error) return error;
        }
        return null;
    }

    private static bool IsType(string? type, JsonElement value) => type switch
    {
        "object" => value.ValueKind == JsonValueKind.Object,
        "array" => value.ValueKind == JsonValueKind.Array,
        "string" => value.ValueKind == JsonValueKind.String,
        "boolean" => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
        "null" => value.ValueKind == JsonValueKind.Null,
        "number" => value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out _),
        "integer" => value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out _),
        _ => false
    };

    private static bool Flag(JsonElement e) => e.ValueKind is JsonValueKind.True or JsonValueKind.False;
    private static bool Count(JsonElement e, int max) =>
        e.ValueKind == JsonValueKind.Number && e.TryGetInt32(out var n) && n >= 0 && n <= max;

    private static WorkContractError? Definition(JsonElement s, string path)
    {
        if (s.ValueKind != JsonValueKind.Object)
            return new("schema.object", path, "Use a schema object.");
        if (!s.EnumerateObject().Any()) return null;
        if (!s.TryGetProperty("type", out var t) || t.ValueKind != JsonValueKind.String ||
            t.GetString() is not ("object" or "array" or "string" or "integer" or "number" or "boolean" or "null"))
            return new("schema.type", path + ".type", "Declare a supported single type.");
        var type = t.GetString();
        foreach (var p in s.EnumerateObject())
        {
            var v = p.Value;
            var at = path + "." + p.Name;
            var valid = p.Name switch
            {
                "type" => true,
                "description" or "title" => v.ValueKind == JsonValueKind.String,
                "properties" => type == "object" && v.ValueKind == JsonValueKind.Object,
                "additionalProperties" => type == "object" && Flag(v),
                "required" => type == "object" && v.ValueKind == JsonValueKind.Array &&
                    v.EnumerateArray().All(x => x.ValueKind == JsonValueKind.String &&
                        !string.IsNullOrWhiteSpace(x.GetString()) &&
                        (s.TryGetProperty("properties", out var props) && props.ValueKind == JsonValueKind.Object &&
                         props.TryGetProperty(x.GetString()!, out _) ||
                         !s.TryGetProperty("additionalProperties", out var extra) || extra.ValueKind == JsonValueKind.True)) &&
                    v.EnumerateArray().Select(x => x.GetString()).Distinct().Count() == v.GetArrayLength(),
                "items" => type == "array",
                "minItems" or "maxItems" => type == "array" && Count(v, MaxChildren),
                "minLength" or "maxLength" => type == "string" && Count(v, MaxPayloadBytes),
                "minimum" or "maximum" => type is "number" or "integer" && IsType(type, v),
                "enum" => type is not ("object" or "array") && v.ValueKind == JsonValueKind.Array &&
                    v.GetArrayLength() is > 0 and <= 64 && v.EnumerateArray().All(x => IsType(type, x)),
                "x-csweet-proof" => type is "array" or "string" && v.ValueKind == JsonValueKind.True,
                _ => false
            };
            if (!valid) return new("schema.keyword", at, "Remove this unsupported constraint or correct its type or bound.");
            if (p.Name == "properties")
                foreach (var child in v.EnumerateObject())
                    if (Definition(child.Value, at + "." + child.Name) is { } invalid) return invalid;
            if (p.Name == "items" && Definition(v, at) is { } itemError) return itemError;
        }
        foreach (var (lo, hi) in Bounds)
            if (s.TryGetProperty(lo, out var min) && s.TryGetProperty(hi, out var max) && min.GetDecimal() > max.GetDecimal())
                return new("schema.range", path + "." + hi, "The upper bound is below the lower bound.");
        return null;
    }

    private static readonly (string, string)[] Bounds =
        [("minLength", "maxLength"), ("minItems", "maxItems"), ("minimum", "maximum")];

    private static bool Same(JsonElement x, JsonElement y) => x.ValueKind == y.ValueKind && x.ValueKind switch
    {
        JsonValueKind.String => x.GetString() == y.GetString(),
        JsonValueKind.Number => x.GetDecimal() == y.GetDecimal(),
        _ => true
    };

    private static bool HasProof(JsonElement v) => v.ValueKind switch
    {
        JsonValueKind.String => !string.IsNullOrWhiteSpace(v.GetString()),
        JsonValueKind.Array => v.GetArrayLength() > 0 && v.EnumerateArray().All(HasProof),
        JsonValueKind.Object => v.EnumerateObject().Any(p => HasProof(p.Value)),
        _ => false
    };

    private static WorkContractError? Match(JsonElement s, JsonElement v, string path, bool proof)
    {
        if (s.TryGetProperty("type", out var type) && !IsType(type.GetString(), v))
            return new("value.type", path, $"Expected {type.GetString()}.");
        if (s.TryGetProperty("enum", out var options) && !options.EnumerateArray().Any(x => Same(x, v)))
            return new("value.enum", path, "Choose an allowed value.");
        proof |= s.TryGetProperty("x-csweet-proof", out _);
        if (proof && !HasProof(v))
            return new("proof.empty", path, "Supply nonblank evidence.");
        if (v.ValueKind == JsonValueKind.Object)
        {
            if (s.TryGetProperty("required", out var fields))
                foreach (var field in fields.EnumerateArray())
                {
                    var key = field.GetString()!;
                    if (!v.TryGetProperty(key, out _)) return new("value.required", path + "." + key, "Supply this field.");
                    if (key == "evidence" && !HasProof(v.GetProperty(key)))
                        return new("proof.empty", path + "." + key, "Supply nonblank evidence.");
                }
            var defined = s.TryGetProperty("properties", out var props);
            var closed = s.TryGetProperty("additionalProperties", out var more) && !more.GetBoolean();
            foreach (var p in v.EnumerateObject())
            {
                var at = path + "." + p.Name;
                if (defined && props.TryGetProperty(p.Name, out var sub))
                {
                    if (Match(sub, p.Value, at, false) is { } error) return error;
                }
                else if (closed) return new("value.additional", at, "Remove the undeclared field.");
            }
            return null;
        }
        if (v.ValueKind is JsonValueKind.String or JsonValueKind.Array or JsonValueKind.Number)
        {
            var (lo, hi) = Bounds[v.ValueKind == JsonValueKind.String ? 0 : v.ValueKind == JsonValueKind.Array ? 1 : 2];
            decimal n;
            if (v.ValueKind == JsonValueKind.String) n = v.GetString()!.EnumerateRunes().Count();
            else if (v.ValueKind == JsonValueKind.Array) n = v.GetArrayLength();
            else if (!v.TryGetDecimal(out n)) return new("value.range", path, "Use a finite decimal number.");
            if (s.TryGetProperty(lo, out var min) && n < min.GetDecimal()) return new("value.minimum", path, $"Does not meet {lo}.");
            if (s.TryGetProperty(hi, out var max) && n > max.GetDecimal()) return new("value.maximum", path, $"Exceeds {hi}.");
        }
        if (v.ValueKind == JsonValueKind.Array && s.TryGetProperty("items", out var items))
        {
            var i = 0;
            foreach (var child in v.EnumerateArray())
                if (Match(items, child, $"{path}[{i++}]", proof) is { } error) return error;
        }
        return null;
    }
}
