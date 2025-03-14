using LLama;
using LLama.Abstractions;
using LLama.Common;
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
        GpuLayerCount = options.Value.GpuLayerCount ?? - 1,
    };

    public LLamaWeights CreateWeights()
    {
        return LLamaWeights.LoadFromFile(ModelParams);
    }
}
