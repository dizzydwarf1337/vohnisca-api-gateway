using System.Text.Json;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json;

namespace Tests;

public class StashImageContractTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("8cad7b4b-4283-4f57-bff3-bb835d008b6d")]
    public void Stash_image_is_optional_and_survives_rpc_to_http(string? imageId)
    {
        var wire = "{\"id\":\"stash\",\"title\":\"Camp supplies\",\"coins\":{\"gp\":3}" +
            (imageId is null ? "" : $",\"imageId\":\"{imageId}\"") + "}";
        var stash = JsonConvert.DeserializeObject<StashData>(wire)!;
        Assert.Equal(imageId, stash.ImageId);
        var http = System.Text.Json.JsonSerializer.SerializeToElement(stash, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(imageId, http.GetProperty("imageId").GetString());
        Assert.Equal("stash", http.GetProperty("id").GetString());
        Assert.Equal(3, http.GetProperty("coins").GetProperty("gp").GetInt32());
    }
}
