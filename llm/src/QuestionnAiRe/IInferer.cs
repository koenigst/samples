namespace QuestionnAiRe;

public interface IInferer
{
    public IAsyncEnumerable<string> InferAsync(InferenceContext context);
}

public class InferenceContext
{
    public IList<PromptPart> Parts { get; init; } = [];

    public int? MaxTokens { get; set; }
}

public record struct PromptPart(PromptPartType Type, string Content);

public enum PromptPartType
{
    Instructions,
    Request,
    Response,
}
