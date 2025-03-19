using LLama;
using LLama.Abstractions;
using LLama.Common;
using LLama.Native;
using Microsoft.Extensions.Options;

namespace QuestionnAiRe.Inference;

internal sealed class LLamaProvider(IOptions<ModelOptions> options)
{
    public IContextParams ContextParams => ModelParams;

    private string ModelPath =>
        Path.GetFullPath(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "llm/models",
            options.Value.ModelName));

    private ModelParams ModelParams => new(ModelPath)
    {
        FlashAttention = true,
        GpuLayerCount = options.Value.GpuLayerCount ?? -1,
        TypeK = GGMLType.GGML_TYPE_Q8_0,
        TypeV = GGMLType.GGML_TYPE_Q8_0,
    };

    public LLamaWeights CreateWeights()
    {
        return LLamaWeights.LoadFromFile(ModelParams);
    }
}
