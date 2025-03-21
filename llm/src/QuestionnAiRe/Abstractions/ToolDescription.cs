namespace QuestionnAiRe.Abstractions;

public sealed class ToolDescription
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyDictionary<string, ToolParameterDescription> Parameters { get; init; }
}

public sealed class ToolParameterDescription
{
    public required string Description { get; init; }
    public required Type Type { get; init; }
    public required object? Default { get; init; }

    public static ToolParameterDescription Create<T>(string description, T? @default = default)
    {
        return new() { Description = description, Type = typeof(T), Default = @default, };
    }
}
