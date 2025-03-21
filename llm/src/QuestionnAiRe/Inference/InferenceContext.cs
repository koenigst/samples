using QuestionnAiRe.Tools;

namespace QuestionnAiRe.Inference;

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
    public IReadOnlyList<ToolCall> ToolCalls { get; init; } = [];
    public ToolResponseIdentity? ToolResponse { get; init; }
}

public enum PromptPartType
{
    Request,
    Response,
    Tool,
}
