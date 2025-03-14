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
        var path = id switch
        {
            ModelId.Medium => FilePaths.GetModel("phi4_medium.gguf"),
            ModelId.MediumInstruct => FilePaths.GetModel("phi4_mini_instruct_unsloth_medium.gguf"),
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown value."),
        };

        return new(path)
        {
            GpuLayerCount = -1,
        };
    }

    public static IInferer CreateInferer(this ModelId id, LLamaWeights weights, LLamaContext context)
    {
        return id switch
        {
            ModelId.Medium => new PhiInferer(context),
            ModelId.MediumInstruct => new PhiMiniInferer(new StatelessExecutor(weights, new ModelParams(""))),
            _ => throw new InvalidOperationException($"Unknown value {id}."),
        };
    }
}
