namespace QuestionnAiRe.Inference;

public interface IPromptSyntaxProvider
{
    string AntiPrompt { get; }
    string ToPrompt(InferenceContext context);
}
