using Microsoft.Extensions.Logging;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Utilities;

namespace QuestionnAiRe;

internal static class Programme
{
    public static async Task Main(string[] args)
    {
        const string defaultPrompt = "knight";

        var prompt = args is [var p, ..] && !string.IsNullOrWhiteSpace(p) ? p : defaultPrompt;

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
        
        var services = new ServiceCollection();
        services.AddInference();
        services.Configure<ModelOptions>(o => o.ModelName = "phi4_mini_instruct_unsloth_medium.gguf");

        ServiceProvider provider;
        await using ((provider = services.BuildServiceProvider()).ConfigureAwait(false))
        {
            StaticLogger.Initialize(provider.GetRequiredService<ILoggerFactory>());
            await foreach (var message in provider.GetRequiredService<IInferer>().InferAsync(inferenceContext).ConfigureAwait(false))
            {
                Console.Write(message);
            }
        }
    }
}
