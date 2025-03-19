using LLama;
using LLama.Abstractions;
using LLama.Common;
using LLama.Native;
using Microsoft.Extensions.Options;

namespace QuestionnAiRe.Inference;

internal sealed class LLamaProvider(IOptions<ModelOptions> options)
{
    static LLamaProvider()
    {
        NativeLibraryConfig.LLama.WithLibrary(LibraryPath);
    }

    public IContextParams ContextParams => ModelParams;

    private static string LocalApplicationPath => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private static string LlmDirectoryPath => ToPath([LocalApplicationPath, "llm",]);
    private static string LibraryPath => ToPath([LlmDirectoryPath, "library", "llama.dll"]);
    private string ModelPath => ToPath([LlmDirectoryPath, "models", options.Value.ModelName]);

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

    private static string ToPath(ReadOnlySpan<string> parts)
    {
        return Path.GetFullPath(Path.Combine(parts));
    }
}
