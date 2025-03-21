using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Tools;

namespace QuestionnAiRe.Syntax;

public sealed class PhiMiniSyntaxProvider : PromptSyntaxProvider
{
    private const string Leading = "<|";
    private const string Trailing = "|>";
    private const string End = $"{Leading}end{Trailing}";
    private const string ToolStart = $"{Leading}tool{Trailing}";
    private const string ToolEnd = $"{Leading}/tool{Trailing}";
    private const string ToolCallStart = $"{Leading}toolcall{Trailing}";
    private const string ToolCallEnd = $"{Leading}/toolcall{Trailing}";

    private static JsonSerializerOptions SerializerOptions { get; } = new() { Converters = { new TypeConverter(), }, };

    public override string AntiPrompt => End;

    public override string ToPrompt(InferenceContext context)
    {
        var builder = new StringBuilder();

        if (context.Instructions is { } instructions)
        {
            AppendRole(builder, "system");
            builder.Append(instructions.Content).AppendLine();

            if (instructions.Tools is [_, ..] tools)
            {
                builder.Append(ToolStart).Append(Format(tools)).Append(ToolEnd).AppendLine();
            }

            AppendEnd(builder);
        }

        foreach (var part in context.Parts)
        {
            AppendType(builder, part.Type);

            if (part.ToolResponse is { } response)
            {
                builder.Append(Format(part.Content, response)).AppendLine();
            }
            else
            {
                builder.Append(part.Content).AppendLine();
            }

            if (part.ToolCalls is [_, ..] calls)
            {
                builder.Append(ToolCallStart).Append(Format(calls)).Append(ToolCallEnd).AppendLine();
            }

            AppendEnd(builder);
        }

        AppendType(builder, PromptPartType.Response);

        return builder.ToString();
    }

    private static void AppendType(StringBuilder builder, PromptPartType type)
    {
        AppendRole(builder, ToRole(type));
    }

    private static void AppendRole(StringBuilder builder, string role)
    {
        builder.Append(Leading).Append(role).Append(Trailing).AppendLine();
    }

    private static void AppendEnd(StringBuilder builder)
    {
        builder.Append(End).AppendLine();
    }

    private static string Format(IEnumerable<ToolDescription> tools)
    {
        return JsonSerializer.Serialize(tools, SerializerOptions);
    }

    private static string Format(IEnumerable<ToolCall> calls)
    {
        return JsonSerializer.Serialize(calls, SerializerOptions);
    }

    private static string Format(string content, ToolResponseIdentity response)
    {
        return JsonSerializer.Serialize(
            new ToolResponseDto
            {
                Name = response.Name,
                Id = response.Id,
                Response = content,
            },
            SerializerOptions);
    }

    private static string ToRole(PromptPartType type)
    {
        return type switch
        {
            PromptPartType.Request => "user",
            PromptPartType.Response => "assistant",
            PromptPartType.Tool => "tool",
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

    private sealed class ToolResponseDto
    {
        public required string Name { get; init; }
        public required Guid Id { get; init; }
        public required string Response { get; init; }
    }
}
