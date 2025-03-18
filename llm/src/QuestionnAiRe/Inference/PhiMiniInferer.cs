using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using LLama.Abstractions;

namespace QuestionnAiRe.Inference;

public sealed class PhiMiniInferer(ILLamaExecutor executor) : InfererBase(executor)
{
    private const string Leading = "<|";
    private const string Trailing = "|>";
    private const string End = $"{Leading}end{Trailing}";
    private const string ToolStart = $"{Leading}tool{Trailing}";
    private const string ToolEnd = $"{Leading}/tool{Trailing}";

    private static JsonSerializerOptions SerializerOptions { get; } = new() { Converters = { new TypeConverter(), }, };

    protected override string AntiPrompt => End;

    protected override string ToPrompt(InferenceContext context)
    {
        return ConvertToPrompt(context);
    }

    public static string ConvertToPrompt(InferenceContext context)
    {
        var builder = new StringBuilder();

        foreach (var (i, part) in context.Parts.Index())
        {
            AppendType(builder, part.Type);
            builder.Append(part.Content).AppendLine();

            if (i == 0 && part.Type == PromptPartType.Instructions && context.Tools.Any())
            {
                builder.Append(ToolStart).Append(Format(context.Tools)).Append(ToolEnd).AppendLine();
            }

            builder.Append(End).AppendLine();
        }

        AppendType(builder, PromptPartType.Response);

        return builder.ToString();
    }

    private static void AppendType(StringBuilder builder, PromptPartType type)
    {
        builder.Append(Leading).Append(ToPromptType(type)).Append(Trailing).AppendLine();
    }

    private static string Format(IEnumerable<ToolDescription> tools)
    {
        return JsonSerializer.Serialize(tools, SerializerOptions);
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

    private sealed class TypeConverter : JsonConverter<Type>
    {
        public override Type? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotSupportedException();
        }

        public override void Write(Utf8JsonWriter writer, Type value, JsonSerializerOptions options)
        {
            var type = value switch
            {
                _ when value == typeof(string) => "str",
                _ => throw new NotSupportedException($"{value} is not supported."),
            };

            writer.WriteStringValue(type);
        }
    }
}
