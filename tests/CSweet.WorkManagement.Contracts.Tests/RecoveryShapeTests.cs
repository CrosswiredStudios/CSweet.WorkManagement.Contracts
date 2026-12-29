using System.Text.Json;
using Xunit;

namespace CSweet.WorkManagement.Contracts.Tests;

public class RecoveryShapeTests
{
    [Fact]
    public void A_personal_read_has_no_project_selector_and_old_facts_still_decode()
    {
        var id = Guid.NewGuid();
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        Assert.Equal(JsonSerializer.Serialize(new { itemId = id }, json),
            JsonSerializer.Serialize(new ReadWorkRecoveryRequest(id), json));
        Assert.Null(JsonSerializer.Deserialize<WorkRecoveryFacts>("{}", json)!.Operation);
    }
}
