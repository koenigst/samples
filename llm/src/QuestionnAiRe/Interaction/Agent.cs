using System.Collections.Immutable;
using Microsoft.Extensions.Options;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Syntax;

namespace QuestionnAiRe.Interaction;

public sealed class Agent(
    Inferer inferer,
    PromptSyntaxProvider syntaxProvider,
    IOptionsSnapshot<AgentOptions> options)
{
    public IAsyncEnumerable<string> Initialize()
    {
        var context = new InferenceContext
        {
            Instructions = new()
            {
                Content = options.Value.Instructions,
                Tools = options.Value.Tools.Select(r => r.Description).ToImmutableArray(),
            },
        };

        return inferer
            .Infer(context)
            .Prepend(syntaxProvider.ToPrompt(context));
    }

    public IAsyncEnumerable<string> Submit(string message)
    {
        var context = new InferenceContext
        {
            Parts = [new(PromptPartType.Request, message),],
        };

        return inferer
            .Infer(context)
            .Prepend(syntaxProvider.ToPrompt(context));
    }
}
