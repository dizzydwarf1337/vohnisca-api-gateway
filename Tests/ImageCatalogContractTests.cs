using System.Text.Json;
using Application.Queries.User.Workshop;

namespace Tests;

public class ImageCatalogContractTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("character")]
    [InlineData("monster")]
    [InlineData("item")]
    [InlineData("spell")]
    [InlineData("scene")]
    public void Existing_and_new_categories_are_accepted(string? kind)
        => Assert.True(new ListImagesValidator().Validate(new ListImages { Kind = kind }).IsValid);

    [Fact]
    public void Unknown_category_is_rejected()
        => Assert.False(new ListImagesValidator().Validate(new ListImages { Kind = "anything" }).IsValid);

    [Fact]
    public void Scene_grid_survives_the_workshop_response()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var row = JsonSerializer.Deserialize<ImageRow>("""
            {"id":"a4504432-8e54-4427-898c-80b95e461693","name":"Forest",
             "kind":"scene","tags":["forest"],"available":false,
             "grid":{"columns":15,"rows":10,"feetPerCell":5}}
            """, options)!;
        Assert.Equal(new ImageGrid(15, 10, 5), row.Grid);
        Assert.False(row.Available);
        var json = JsonSerializer.SerializeToElement(row, options);
        Assert.Equal(15, json.GetProperty("grid").GetProperty("columns").GetInt32());
    }

    [Fact]
    public void Old_image_rows_do_not_require_grid()
    {
        var row = JsonSerializer.Deserialize<ImageRow>("""
            {"id":"a4504432-8e54-4427-898c-80b95e461693","name":"Portrait",
             "kind":"character","tags":[],"available":true}
            """, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.Null(row.Grid);
    }
}
