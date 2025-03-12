using System.Diagnostics;
using LLama;
using LLama.Common;

namespace QuestionnAiRe;

internal static class Programme
{
    public static async Task Main(string[] args)
    {
        const string defaultPrompt = "gri";
        var prompt = args is [var p, ..] && string.IsNullOrWhiteSpace(p) ? p: defaultPrompt;

        var firstCharacterWatch = Stopwatch.StartNew();

        var modelParameters = new ModelParams(FilePaths.GetModel("model_medium.gguf"))
        {
            GpuLayerCount = -1,
        };

        using var weights = await LLamaWeights.LoadFromFileAsync(modelParameters).ConfigureAwait(false);
        using var context = new LLamaContext(weights, modelParameters);
        var inferer = new PhiInferer(context);

        var inferenceContext = new InferenceContext
        {
            MaxTokens = 256,
            Parts = prompt switch
            {
                "gri" => [new(PromptPartType.Request, "Verzell mir e gschicht vo de bündner bergä, als ob du en bündner bergbuur wärsch."),],
                "knight" => [
                    new(PromptPartType.Instructions, "You are a medieval knight and must provide explanations to modern people."),
                    new(PromptPartType.Request, "How should I explain the Internet?"),
                ],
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
