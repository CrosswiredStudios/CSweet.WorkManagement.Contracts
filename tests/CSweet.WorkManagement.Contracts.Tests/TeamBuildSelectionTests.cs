using System.Text.Json;
using Xunit;

namespace CSweet.WorkManagement.Contracts.Tests;

public sealed class TeamBuildSelectionTests
{
    [Fact]
    public void RecipeRequirementsAreOptionalAndIndependentOfCertification()
    {
        var legacy = new { key = "sample", operations = new[] { "build" }, targetKeys = new[] { "web" },
            configurationSchema = new {}, requiredEnvironmentProfileKeys = new[] { "linux" },
            certificationFixtures = new[] { new { key = "fixture", resource = "fixtures/demo", expectedCheckKeys = new[] { "smoke" } } } };
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var recipe = JsonSerializer.SerializeToElement(legacy).Deserialize<ToolchainRecipeDefinition>(options)!;
        Assert.Empty(recipe.ProjectRequirements);
        var declared = recipe with { ProjectRequirements = ["Supply a site manifest"] };
        var read = JsonSerializer.SerializeToElement(declared, options).Deserialize<ToolchainRecipeDefinition>(options)!;
        Assert.Equal(declared.ProjectRequirements, read.ProjectRequirements);
        Assert.Equal("smoke", Assert.Single(Assert.Single(read.CertificationFixtures).ExpectedCheckKeys));
    }

    [Fact]
    public void CoordinatorReceivesTheFailedCandidateAndBuilderAdvice()
    {
        var board = Guid.NewGuid();
        var input = new CoordinatePipelineRecovery(board, new(Guid.NewGuid(), board, Guid.NewGuid(),
            Guid.NewGuid(), Guid.NewGuid(), new string('a', 40), "custom", "T-1", "compile", "failed", 0),
            new(PipelineRecovery.Repair));
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var wire = JsonSerializer.SerializeToElement(input, options);
        Assert.Equal(input, wire.Deserialize<CoordinatePipelineRecovery>(options));
    }

    [Fact]
    public void AssessmentPreservesExactChoiceAndLegacyTermsNeverCreateOne()
    {
        var first = new AssessProjectPipeline(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()) { BuildTerms = ["sample"] };
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        Assert.Null(JsonSerializer.Deserialize<AssessProjectPipeline>(JsonSerializer.Serialize(first, json), json)!.Selection);
        var provider = Guid.NewGuid();
        var key = provider.ToString("N");
        var options = new PipelineSelectionOptions(new Dictionary<string, PipelineSelection>
        {
            [key] = new(new(Guid.NewGuid(), provider, "sample.custom", "browser", JsonSerializer.SerializeToElement(new { mode = "team" })), "public")
        });
        var choice = JsonSerializer.Deserialize<PipelineSelectionOptions>(JsonSerializer.Serialize(options, json), json)!.PipelineChoices[key];
        var request = first with { Selection = choice };
        var saved = JsonSerializer.Deserialize<AssessProjectPipeline>(JsonSerializer.Serialize(request, json), json)!.Selection!;
        Assert.Equal(provider, saved.Build.ProviderInstallationId);
        Assert.Equal("sample.custom", saved.Build.RecipeKey);
        Assert.Equal("team", saved.Build.Configuration.GetProperty("mode").GetString());
        Assert.Equal("public", saved.WebRoot);
    }
}
