using LLama;
using LLama.Abstractions;
using LLama.Common;

namespace QuestionnAiRe.Inference;

public abstract class InfererBase(ILLamaExecutor executor) : IInferer
{
    protected InfererBase(LLamaContext context)
        : this(new InteractiveExecutor(context))
    {
    }

    protected abstract string AntiPrompt { get; }

    public IAsyncEnumerable<string> InferAsync(InferenceContext context)
    {
        var parameters = new InferenceParams
        {
            AntiPrompts = [AntiPrompt,],
        };

        if (context.MaxTokens is { } tokens)
        {
            parameters.MaxTokens = tokens;
        }

        return executor.InferAsync(ToPrompt(context), parameters);
    }

    protected abstract string ToPrompt(InferenceContext context);
}
