using System.Collections.Immutable;

namespace QuestionnAiRe.Inference;

public interface IInferer
{
    public IAsyncEnumerable<string> InferAsync(InferenceContext context);
}

public class InferenceContext
{
    public IList<PromptPart> Parts { get; init; } = [];

    public IReadOnlyList<ToolDescription> Tools { get; init; } = [];

    public int? MaxTokens { get; set; }
}

public record struct PromptPart(PromptPartType Type, string Content);

public enum PromptPartType
{
    Instructions,
    Request,
    Response,
}

public class ToolDescription
{
    public required string Name { get; init; }
    public required string Description { get; init; }

    public required IReadOnlyDictionary<string, ToolParameterDescription> Parameters { get; init; }
        = ImmutableDictionary<string, ToolParameterDescription>.Empty;
}

public class ToolParameterDescription
{
    public required string Description { get; init; }
    public required Type Type { get; init; }
    public required object? Default { get; init; }

    public static ToolParameterDescription Create<T>(string description, T? @default = default)
    {
        return new() { Description = description, Type = typeof(T), Default = @default, };
    }
}
