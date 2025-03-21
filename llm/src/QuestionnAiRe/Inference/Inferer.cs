namespace QuestionnAiRe.Inference;

public abstract class Inferer
{
    public abstract IAsyncEnumerable<string> Infer(InferenceContext context);
}
