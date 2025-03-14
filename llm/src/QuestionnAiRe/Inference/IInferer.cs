using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QuestionnAiRe.Inference;

public interface IInferer
{
    public IAsyncEnumerable<string> InferAsync(InferenceContext context);
}

public sealed class InferenceContext
{
    public IList<PromptPart> Parts { get; init; } = [];

    public IReadOnlyList<ToolDescription> Tools { get; set; } = [];

    public int? MaxTokens { get; set; }
}

public record struct PromptPart(PromptPartType Type, string Content);

public enum PromptPartType
{
    Instructions,
    Request,
    Response,
}

public sealed class ToolDescription
{
    public required string Name { get; init; }
    public required string Description { get; init; }

    public required IReadOnlyDictionary<string, ToolParameterDescription> Parameters { get; init; }
        = ImmutableDictionary<string, ToolParameterDescription>.Empty;
}

public sealed class ToolParameterDescription
{
    public required string Description { get; init; }

    [JsonConverter(typeof(ParameterTypeConverter))]
    public required Type Type { get; init; }

    public required object? Default { get; init; }

    public static ToolParameterDescription Create<T>(string description, T? @default = default)
    {
        return new() { Description = description, Type = typeof(T), Default = @default, };
    }

    private sealed class ParameterTypeConverter : JsonConverter<Type>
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
