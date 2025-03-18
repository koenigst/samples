namespace QuestionnAiRe.Inference;

public interface IInferer
{
    public IAsyncEnumerable<string> InferAsync(InferenceContext context);
}

public sealed class InferenceContext
{
    public InferenceInstructions? Instructions { get; set; }

    public IList<PromptPart> Parts { get; init; } = [];

    public int? MaxTokens { get; set; }
}

public sealed class InferenceInstructions
{
    public required string Content { get; set; }

    public IReadOnlyList<ToolDescription> Tools { get; set; } = [];
}

public sealed record PromptPart(PromptPartType Type, string Content)
{
    public IReadOnlyList<ToolCall> ToolCalls { get; init; }
    public ToolResponseIdentity? ToolResponse { get; init; }
}

public enum PromptPartType
{
    Request,
    Response,
    Tool,
}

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

public sealed class ToolCall
{
    public required string Name { get; init; }
    public required IReadOnlyDictionary<string, object> Parameters { get; init; }
    public Guid? Id { init; get; }
}

public sealed class ToolResponseIdentity
{
    public required string Name { get; init; }
    public required Guid Id { init; get; }
}
