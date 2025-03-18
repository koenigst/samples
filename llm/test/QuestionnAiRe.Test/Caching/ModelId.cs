using LLama;
using LLama.Abstractions;
using LLama.Common;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe.Caching;

public enum ModelId
{
    MediumInstruct,
}

public static class ModelIdExtensions
{
    public static ModelParams ToParams(this ModelId id)
    {
        var modelName = id switch
        {
            ModelId.MediumInstruct => "phi4_mini_instruct_unsloth_medium.gguf",
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown value."),
        };

        return new(FilePaths.GetModel(modelName))
        {
            GpuLayerCount = id switch
            {
                ModelId.MediumInstruct => 10,
                _ => -1,
            },
        };
    }

    public static IInferer CreateInferer(this ModelId id, LLamaWeights weights, IContextParams parameters)
    {
        return id switch
        {
            ModelId.MediumInstruct => new PhiMiniInferer(new StatelessExecutor(weights, parameters)),
            _ => throw new InvalidOperationException($"Unknown value {id}."),
        };
    }
}
