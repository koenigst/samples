using QuestionnAiRe.Abstractions;

namespace QuestionnAiRe.Interaction;

public sealed class Agent(
    Inferer inferer,
    PromptSyntaxProvider syntaxProvider)
{
    public IAsyncEnumerable<string> Initialize()
    {
        var context = new InferenceContext
        {
            Instructions = new()
            {
                Content =
                    """
                    You are a kind and helpfull assistant that uses the provided tools.
                    If a tool can provide additional information on a topic call the tool instead of using your knowledge.
                    """,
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
