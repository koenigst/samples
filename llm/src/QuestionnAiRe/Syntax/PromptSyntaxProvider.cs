using QuestionnAiRe.Inference;

namespace QuestionnAiRe.Syntax;

public abstract class PromptSyntaxProvider
{
    public abstract string AntiPrompt { get; }
    public abstract string ToPrompt(InferenceContext context);
}
