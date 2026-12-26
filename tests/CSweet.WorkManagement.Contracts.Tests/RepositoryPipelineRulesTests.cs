using System.Text;
using System.Text.Json;

namespace CSweet.WorkManagement.Contracts.Tests;

public class RepositoryPipelineRulesTests
{
    [Theory]
    [InlineData("""{"version":1,"steps":[],"outputs":[],"version":1}""")]
    [InlineData("""{"version":1,"steps":[{"id":"setup","kind":"declare-software"}],"outputs":[]}""")]
    [InlineData("""{"version":1,"steps":[],"outputs":[{"id":"site","kind":"static-site","path":".","path":"app"}]}""")]
    public void Rejects_unsupported_or_duplicate_properties(string json) =>
        Assert.Throws<JsonException>(() => RepositoryPipelineRules.Parse(Encoding.UTF8.GetBytes(json)));

    [Fact]
    public void Managed_site_excludes_arbitrary_commands_and_other_outputs()
    {
        var recipe = new ProjectDeclaration(1, [], [new("site", "static-site", "dist")]) {
            ManagedBuild = RepositoryPipelineRules.OfficeNodeStatic,
            Environment = new("linux", "x64", new(1, 1024, 4096)) { TemplateId = "approved" }
        };
        static ProjectDeclaration RoundTrip(ProjectDeclaration d) =>
            RepositoryPipelineRules.Parse(JsonSerializer.SerializeToUtf8Bytes(d, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        Assert.Equal(recipe.ManagedBuild, RoundTrip(recipe).ManagedBuild);
        foreach (var other in new[] {
            recipe with { ManagedBuild = "unknown" }, recipe with { Environment = null },
            recipe with { Steps = [new("extra", ["node"])] },
            recipe with { Software = [new("tool", "tool", "1", "guest:/usr/bin/tool", new string('a',64), "test")] },
            recipe with { Outputs = [new("site", "static-site", ".")] },
            recipe with { Outputs = [.. recipe.Outputs, new("log", "file", "build.log")] }
        }) Assert.Throws<InvalidDataException>(() => RoundTrip(other));
    }

    [Fact]
    public void Every_command_requires_a_tool_and_repository_bytes_must_match()
    {
        var plan = RepositoryPipelineRules.Parse("""{"version":1,"steps":[{"id":"build","argv":["node","build.js"]}],"outputs":[]}"""u8.ToArray());
        Assert.Equal("Declare node with its exact software identity before running build.",
            Assert.Throws<InvalidDataException>(() => RepositoryPipelineRules.Inventory(plan, [], _ => null)).Message);
        var tool = new SoftwareItem("tool", "node", "22.12.0", "repo:bin/node",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData("fixture"u8)).ToLowerInvariant(), "Build");
        plan = plan with { Software = [tool] };
        Assert.Throws<InvalidDataException>(() => RepositoryPipelineRules.Inventory(plan, [], _ => []));
        Assert.Equal(tool, Assert.Single(RepositoryPipelineRules.Inventory(plan, [], _ => "fixture"u8.ToArray())));
        Assert.Throws<ArgumentException>(() => RepositoryPipelineRules.Identity(tool with { Version = "latest" }));
        Assert.Throws<InvalidDataException>(() => RepositoryPipelineRules.Inventory(plan, ["package-lock.json"],
            path => path == "package-lock.json" ? """{"packages":{"node_modules/example":{}}}"""u8.ToArray() : "fixture"u8.ToArray()));
    }
}
