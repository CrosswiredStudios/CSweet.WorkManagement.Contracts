using System.Text.Json;
using CSweet.WorkManagement.Contracts;
using Xunit;

public class DeliveryEvidencePageTests
{
    [Fact]
    public void Paging_is_opt_in_and_round_trips_the_complete_length()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var request = new ReadWorkDeliveryEvidenceRequest(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var response = new WorkDeliveryEvidenceResponse(new(new string('a',64),1,[],[]),[],[1,2]);
        Assert.False(JsonSerializer.SerializeToElement(request, options).TryGetProperty("archiveOffset",out _));
        Assert.False(JsonSerializer.SerializeToElement(response, options).TryGetProperty("archiveLength",out _));
        Assert.Equal(0, JsonSerializer.SerializeToElement(request with { ArchiveOffset = 0 }, options).GetProperty("archiveOffset").GetInt32());
        var wire = JsonSerializer.SerializeToElement(response with { ArchiveOffset = 16777216, ArchiveLength = 16777218 }, options);
        var page = wire.Deserialize<WorkDeliveryEvidenceResponse>(options)!;
        Assert.Equal(16777216, page.ArchiveOffset);
        Assert.Equal(16777218, page.ArchiveLength);
        Assert.Equal(response.Archive, page.Archive);
    }
}
