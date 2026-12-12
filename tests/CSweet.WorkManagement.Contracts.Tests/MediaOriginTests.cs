using System.Text.Json;
using Xunit;

namespace CSweet.WorkManagement.Contracts.Tests;

public class MediaOriginTests
{
    [Fact]
    public void Project_and_conversation_requests_round_trip()
    {
        var data = JsonSerializer.SerializeToElement(new { });
        var project = new RequestMediaJobRequest(Guid.NewGuid(), null, Guid.NewGuid(),
            MediaOperationTypeKeys.ImageGenerateV1, data, data, "test");
        Assert.Null(project.Origin);
        var chat = project with { WorkstreamId = Guid.Empty, Origin = new(Guid.NewGuid(), Guid.NewGuid()) };
        var result = JsonSerializer.Deserialize<RequestMediaJobRequest>(JsonSerializer.Serialize(chat));
        Assert.Equal(chat.Origin, result!.Origin);
    }
}
