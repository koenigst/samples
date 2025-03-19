using LLama.Abstractions;
using LLama.Common;

namespace QuestionnAiRe.Inference;

public sealed class LlamaInferer(ILLamaExecutor executor, IPromptSyntaxProvider syntaxProvider) : IInferer
{
    public IAsyncEnumerable<string> InferAsync(InferenceContext context)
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
