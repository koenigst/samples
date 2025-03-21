using LLama.Abstractions;
using LLama.Common;
using QuestionnAiRe.Abstractions;

namespace QuestionnAiRe.Inference;

public sealed class LlamaInferer(ILLamaExecutor executor, PromptSyntaxProvider syntaxProvider) : Inferer
{
    public override IAsyncEnumerable<string> Infer(InferenceContext context)
    {
        var parameters = new InferenceParams
        {
            AntiPrompts = [syntaxProvider.AntiPrompt,],
        };

        if (context.MaxTokens is { } tokens)
        {
            parameters.MaxTokens = tokens;
        }

        var prompt = syntaxProvider.ToPrompt(context);
        return executor.InferAsync(prompt, parameters);
    }
}
