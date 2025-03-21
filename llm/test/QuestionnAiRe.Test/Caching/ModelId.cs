using QuestionnAiRe.Abstractions;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe.Caching;

public enum ModelId
{
    MediumInstruct,
}

public static class ModelIdExtensions
{
    public static string GetModelName(this ModelId id)
    {
        return id switch
        {
            ModelId.MediumInstruct => "phi4_mini_instruct_unsloth_medium.gguf",
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown value."),
        };
    }

    public static PromptSyntaxProvider GetSyntax(this ModelId id)
    {
        return id switch
        {
            ModelId.MediumInstruct => new PhiMiniSyntaxProvider(),
            _ => throw new InvalidOperationException($"Unknown value {id}."),
        };
    }
}
