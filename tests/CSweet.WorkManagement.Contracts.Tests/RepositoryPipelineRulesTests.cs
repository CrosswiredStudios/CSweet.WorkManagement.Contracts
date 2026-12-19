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
