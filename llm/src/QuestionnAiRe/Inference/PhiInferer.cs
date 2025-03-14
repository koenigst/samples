using System.Text;
using LLama;

namespace QuestionnAiRe.Inference;

public sealed class PhiInferer(LLamaContext context) : InfererBase(context)
{
    private const string ImStart = "<|im_start|>";
    private const string ImSeparator = "<|im_sep|>";
    private const string ImEnd = "<|im_end|>";

    protected override string AntiPrompt => ImEnd;

    protected override string ToPrompt(InferenceContext context)
    {
        var builder = new StringBuilder();

        foreach (var part in context.Parts)
        {
            builder.Append(ImStart).Append(ToPromptType(part.Type)).Append(ImSeparator).AppendLine();
            builder.Append(part.Content).Append(ImEnd).AppendLine();
        }

        builder.Append(ImStart).Append(ToPromptType(PromptPartType.Response)).Append(ImSeparator).AppendLine();

        return builder.ToString();
    }

    private static string ToPromptType(PromptPartType type)
    {
        return type switch
        {
            PromptPartType.Instructions => "system",
            PromptPartType.Request => "user",
            PromptPartType.Response => "assistant",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown value."),
        };
    }
}
