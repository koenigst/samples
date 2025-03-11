using System.Text;
using LLama;

namespace QuestionnAiRe;

public sealed class WizardLmInferer(LLamaContext context) : InfererBase(context)
{
    private const string End = "</s>";

    protected override string AntiPrompt => End;

    protected override string ToPrompt(InferenceContext context)
    {
        var builder = new StringBuilder();

        var parts = context.Parts.AsEnumerable();
        if (context.Parts is [{ Type: PromptPartType.Instructions, Content: var content, }, ..])
        {
            builder.Append(content).Append(End).AppendLine();
            parts = parts.Skip(1);
        }

        foreach (var part in parts)
        {
            builder.Append(ToPromptType(part.Type)).Append(':').AppendLine();
            builder.Append(part.Content).Append(End).AppendLine();
        }

        builder.Append(ToPromptType(PromptPartType.Response)).AppendLine();

        return builder.ToString();
    }

    private static string ToPromptType(PromptPartType type)
    {
        return type switch
        {
            PromptPartType.Instructions => throw new NotSupportedException($"{nameof(PromptPartType.Instructions)} is not supported after the first message."),
            PromptPartType.Request => "user",
            PromptPartType.Response => "assistant",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown value."),
        };
    }
}
