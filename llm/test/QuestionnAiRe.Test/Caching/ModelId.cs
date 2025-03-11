using System.ComponentModel;
using LLama;
using LLama.Common;

namespace QuestionnAiRe.Caching;

public enum ModelId
{
    Small,
    Medium,
}

public static class ModelIdExtensions
{
    public static ModelParams ToParams(this ModelId id)
    {
        var path = id switch
        {
            ModelId.Small => FilePaths.GetModel("model_small.gguf"),
            ModelId.Medium => FilePaths.GetModel("model_medium.gguf"),
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown value."),
        };

        return new(path)
        {
            GpuLayerCount = -1,
        };
    }

    public static IInferer CreateInferer(this ModelId id, LLamaContext context)
    {
        return id switch
        {
            ModelId.Small => new WizardLmInferer(context),
            ModelId.Medium => new PhiInferer(context),
            _ => throw new InvalidOperationException($"Unknown value {id}."),
        };
    }
}
