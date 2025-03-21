namespace QuestionnAiRe.Tools;

public sealed class ToolCall
{
    public required string Name { get; init; }
    public required IReadOnlyDictionary<string, object> Parameters { get; init; }
    public Guid? Id { init; get; }
}

public sealed record ToolResponse(ToolResponseIdentity Identity, string Content);

public sealed class ToolResponseIdentity
{
    public required string Name { get; init; }
    public required Guid Id { init; get; }
}
