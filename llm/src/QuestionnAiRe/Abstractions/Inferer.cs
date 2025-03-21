namespace QuestionnAiRe.Abstractions;

public abstract class Inferer
{
    public abstract IAsyncEnumerable<string> Infer(InferenceContext context);
}
