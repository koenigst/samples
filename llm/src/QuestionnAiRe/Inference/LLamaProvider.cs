using LLama;
using LLama.Abstractions;
using LLama.Common;
using LLama.Native;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QuestionnAiRe.Utilities;

namespace QuestionnAiRe.Inference;

internal sealed class LLamaProvider(IOptions<ModelOptions> options)
{
    static LLamaProvider()
    {
        NativeLibraryConfig.LLama.WithLibrary(LibraryPath);
        NativeLibraryConfig.All.WithLogCallback(Log);
    }

    public IContextParams ContextParams => ModelParams;

    private static string LocalApplicationPath => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private static string LlmDirectoryPath => ToPath([LocalApplicationPath, "llm",]);
    private static string LibraryPath => ToPath([LlmDirectoryPath, "library", "llama.dll"]);
    private string ModelPath => ToPath([LlmDirectoryPath, "models", options.Value.Name]);

    private ModelParams ModelParams => new(ModelPath)
    {
        //FlashAttention = true,
        GpuLayerCount = options.Value.GpuLayerCount ?? -1,
        //TypeK = GGMLType.GGML_TYPE_Q8_0,
        //TypeV = GGMLType.GGML_TYPE_Q8_0,
    };

    public LLamaWeights CreateWeights()
    {
        return LLamaWeights.LoadFromFile(ModelParams);
    }

    private static string ToPath(ReadOnlySpan<string> parts)
    {
        return Path.GetFullPath(Path.Combine(parts));
    }

    private static void Log(LLamaLogLevel level, string message)
    {
        var mappedLevel = level switch
        {
            LLamaLogLevel.None => LogLevel.None,
            LLamaLogLevel.Debug => LogLevel.Debug,
            LLamaLogLevel.Info => LogLevel.Information,
            LLamaLogLevel.Warning => LogLevel.Warning,
            LLamaLogLevel.Error => LogLevel.Error,
            LLamaLogLevel.Continue => LogLevel.None,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown log level."),
        };

        StaticLogger.Factory.CreateLogger<LLamaProvider>().Log(mappedLevel, message.Trim());
    }
}
