using LLama.Common;
using LLama.Native;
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

    public static ModelParams ToParams(this ModelId id)
    {
        var modelName = id switch
        {
            ModelId.MediumInstruct => "phi4_mini_instruct_unsloth_medium.gguf",
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown value."),
        };

        return new(FilePaths.GetModel(modelName))
        {
            FlashAttention = true,
            GpuLayerCount = -1,
            TypeK = GGMLType.GGML_TYPE_Q8_0,
            TypeV = GGMLType.GGML_TYPE_Q8_0,
        };
    }

    public static IPromptSyntaxProvider GetSyntax(this ModelId id)
    {
        return id switch
        {
            ModelId.MediumInstruct => new PhiMiniSyntaxProvider(),
            _ => throw new InvalidOperationException($"Unknown value {id}."),
        };
    }
}
