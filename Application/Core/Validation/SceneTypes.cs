namespace Application.Core.Validation;

public static class SceneTypes
{
    public const string Table = "table";

    public static bool IsKnown(string? sceneType) => sceneType is Table;
}