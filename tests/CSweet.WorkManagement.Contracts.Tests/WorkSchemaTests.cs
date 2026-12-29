using System.Text.Json;
using Xunit;

namespace CSweet.WorkManagement.Contracts.Tests;

public class WorkSchemaTests
{
    private const string Schema = """
        {"type":"object","additionalProperties":false,"required":["proof","score"],"properties":{
          "proof":{"type":"array","maxItems":2,"minItems":1,"items":{"type":"string","minLength":1,"maxLength":6,"x-csweet-proof":true}},
          "score":{"type":"integer","minimum":1,"maximum":20,"enum":[1,10,20]}}}
        """;

    [Theory]
    [InlineData("""{"score":10,"proof":["A"]}""", null)]
    [InlineData("""{"proof":["🎲"],"score":1}""", null)]
    [InlineData("""{"proof":["A","B"],"score":20}""", null)]
    [InlineData("""{"proof":[]}""", "output.score")]
    [InlineData("""{"score":1,"proof":[]}""", "output.proof")]
    [InlineData("""{"score":1,"proof":["  "]}""", "output.proof[0]")]
    [InlineData("""{"score":1,"proof":["1234567"]}""", "output.proof[0]")]
    [InlineData("""{"score":1,"proof":["A",false]}""", "output.proof[1]")]
    [InlineData("""{"score":1,"proof":["A","B","C"]}""", "output.proof")]
    [InlineData("""{"score":2,"proof":["A"]}""", "output.score")]
    [InlineData("""{"score":10,"proof":["A"],"secret":true}""", "output.secret")]
    [InlineData("""{"score":1,"score":10,"proof":["A"]}""", "output")]
    public void Check_values(string json, string? path) =>
        Assert.Equal(path, WorkSchema.Check(Schema, JsonSerializer.Deserialize<JsonElement>(json))?.Path);

    [Theory]
    [InlineData("""{"type":"array","items":{"type":"invented"}}""")]
    [InlineData("""{"type":"object","properties":{"a":{"type":"string","pattern":"."}}}""")]
    [InlineData("""{"type":"object","required":["a"],"additionalProperties":false}""")]
    [InlineData("""{"type":"array","minItems":-1}""")]
    [InlineData("""{"type":"string","maxLength":0,"minLength":1}""")]
    [InlineData("""{"type":"string","type":"array"}""")]
    [InlineData("""{"type":"string","minimum":1}""")]
    [InlineData("""{"type":"array","items":null}""")]
    [InlineData("""{"type":"object","$ref":"local"}""")]
    [InlineData("""{"type":"object","properties":{"t":{"type":"number","enum":["1"]}}}""")]
    [InlineData("null")]
    public void Definition_checks_all_branches(string schema) =>
        Assert.NotNull(WorkSchema.CheckDefinition(schema));

    [Fact]
    public void Limits_also_apply_to_unconstrained_fields()
    {
        Assert.Equal("value.size", WorkSchema.Check("{}", JsonSerializer.SerializeToElement(new string('a', WorkSchema.MaxPayloadBytes)))?.Code);
        Assert.Equal("value.depth", WorkSchema.Check("{}", JsonSerializer.Deserialize<JsonElement>(new string('[', 26) + "0" + new string(']', 26)))?.Code);
        Assert.Equal("value.duplicate", WorkSchema.Check("{}", JsonSerializer.Deserialize<JsonElement>("""{"a":{"b":0,"b":1}}"""))?.Code);
    }
}
