using System.Diagnostics;
using LLama;
using LLama.Common;

namespace QuestionnAiRe;

internal static class Programme
{
    public static async Task Main()
    {
        var firstCharacterWatch = Stopwatch.StartNew();

        var modelParameters = new ModelParams(FilePaths.GetModel("model_medium.gguf"))
        {
            GpuLayerCount = -1,
        };

        var inferenceParameters = new InferenceParams
        {
            AntiPrompts = ["</s>", "<|im_end|>",],
            MaxTokens = 256,
        };

        var weights = await LLamaWeights.LoadFromFileAsync(modelParameters).ConfigureAwait(false);
        using var context = new LLamaContext(weights, modelParameters);
        var executor = new InteractiveExecutor(context);

        const string prompt =
            """
            A chat between a curious user and an artificial intelligence assistant.
            The assistant gives helpful, detailed, and polite answers to the user's questions.
            USER: Hi
            ASSISTANT: Hello.</s>
            USER: Who are you? 
            ASSISTANT: I am WizardLM.</s>
            USER: Write 10 sentences of lorem ipsum
            ASSISTANT: 
            """;

        const string promptPhi1 =
            """
            <|im_start|>system<|im_sep|>
            You are a medieval knight and must provide explanations to modern people.<|im_end|>
            <|im_start|>user<|im_sep|>
            How should I explain the Internet?<|im_end|>
            <|im_start|>assistant<|im_sep|>
            """;

        const string promptGri1 =
            """
            <|im_start|>user<|im_sep|>
            Verzell mir e gschicht vo de bündner bergä, als ob du en bündner bergbuur wärsch.<|im_end|>
            <|im_start|>assistant<|im_sep|>
            """;

        const string prompt3 = "USER: Write 2 sentences of lorem ipsum ASSISTANT: ";
        const string prompt4 = "USER: Write a sentence of lorem ipsum\nASSISTANT: ";

        const string prompt2 = "A chat between a human user and an artificial assistant. The assistant is polite and gives short answers. USER: Hello Wizard ASSISTANT: Hello User</s>USER: Hello Sorcerer ASSISTANT: Hello User</s>USER: Hello Warlock ASSISTANT: ";

        var allCharactersWatch = Stopwatch.StartNew();
        var isFirst = true;
        await foreach (var message in executor.InferAsync(promptGri1, inferenceParameters).ConfigureAwait(false))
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
