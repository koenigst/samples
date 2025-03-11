using LLama;
using LLama.Common;

namespace QuestionnAiRe;

public abstract class InfererBase(LLamaContext context) : IInferer
{
    private readonly InteractiveExecutor _executor = new(context);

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

        return _executor.InferAsync(ToPrompt(context), parameters);
    }

    protected abstract string ToPrompt(InferenceContext context);
}
