using LLama;
using LLama.Common;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe.Caching;

public enum ModelId
{
    Medium,
    MediumInstruct,
}

public static class ModelIdExtensions
{
    public static ModelParams ToParams(this ModelId id)
    {
        var modelName = id switch
        {
            ModelId.Medium => "phi4_medium.gguf",
            ModelId.MediumInstruct => "phi4_mini_instruct_unsloth_medium.gguf",
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown value."),
        };

        return new(FilePaths.GetModel(modelName))
        {
            GpuLayerCount = id switch
            {
                ModelId.MediumInstruct => 5,
                _ => -1,
            },
        };
    }

    public static IInferer CreateInferer(this ModelId id, LLamaWeights weights, LLamaContext context)
    {
        return id switch
        {
            ModelId.Medium => new PhiInferer(context),
            ModelId.MediumInstruct => new PhiMiniInferer(new StatelessExecutor(weights, context.Params)),
            _ => throw new InvalidOperationException($"Unknown value {id}."),
        };
    }
}
