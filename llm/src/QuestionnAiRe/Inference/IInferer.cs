namespace QuestionnAiRe.Inference;

public interface IInferer
{
    IAsyncEnumerable<string> InferAsync(InferenceContext context);
}
