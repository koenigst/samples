using System.Diagnostics;
using LLama;
using LLama.Common;
using LLama.Native;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe;

internal static class Programme
{
    public static async Task Main(string[] args)
    {
        var libraryPath = Path.GetFullPath(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "llm/library",
            "llama.dll"));
        NativeLibraryConfig.LLama.WithLibrary(libraryPath);

        const string defaultPrompt = "gri";
        var prompt = args is [var p, ..] && !string.IsNullOrWhiteSpace(p) ? p : defaultPrompt;

        var firstCharacterWatch = Stopwatch.StartNew();

        var modelParameters = new ModelParams(FilePaths.GetModel("phi4_mini_instruct_unsloth_medium.gguf"))
        {
            GpuLayerCount = 20,
        };

        using var weights = await LLamaWeights.LoadFromFileAsync(modelParameters).ConfigureAwait(false);
        using var context = new LLamaContext(weights, modelParameters);
        var inferer = new PhiMiniInferer(new StatelessExecutor(weights, modelParameters));

        var inferenceContext = new InferenceContext
        {
            Instructions = prompt switch
            {
                "knight" => new() { Content = "You are a medieval knight and must provide explanations to modern people.", },
                _ => null,
            },
            MaxTokens = 256,
            Parts = prompt switch
            {
                "gri" => [new(PromptPartType.Request, "Verzell mir e gschicht vo de bündner bergä, als ob du en bündner bergbuur wärsch."),],
                "knight" => [new(PromptPartType.Request, "How should I explain the Internet?"),],
                _ => throw new InvalidOperationException($"Unknown prompt {prompt}."),
            },
        };

        var allCharactersWatch = Stopwatch.StartNew();
        var isFirst = true;
        await foreach (var message in inferer.InferAsync(inferenceContext).ConfigureAwait(false))
        {
            if (isFirst)
            {
                Console.WriteLine($"Time to first character: {firstCharacterWatch.Elapsed}");
                isFirst = false;
            }
            Console.Write(message);
        }

        Console.WriteLine($"Characters: {allCharactersWatch.Elapsed}");
    }
}
