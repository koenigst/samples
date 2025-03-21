using QuestionnAiRe.Tools;

namespace QuestionnAiRe.Stories;

public sealed class StoryDetailsTool(StoriesRepository repository) : Tool, IDescribedTool
{
    public static ToolDescription Description => new()
    {
        Name = "story_details",
        Description = "Retrieves the detailed description of a user stories.",
        Parameters = new Dictionary<string, ToolParameterDescription>
        {
            {
                "id",
                ToolParameterDescription.Create<string>(
                    """
                    The identifier of the user story that should be retrieved.
                    The identifier starts with a # and ends with an alphanumeric sequence of characters without whitespace.
                    """)
            },
        },
    };

    public override async ValueTask<string> ExecuteAsync(ToolCall input, CancellationToken cancellationToken)
    {
        if (!(input.Parameters.TryGetValue("id", out var value) && value is string id))
        {
            return
                """
                The parameter id is missing.
                Try again and pass a valid id parameter to the tool call.
                The id starts with a # and ends with an alphanumeric sequence of characters without whitespace.
                """;
        }

        return await repository.TryGetAsync(Normalize(id), cancellationToken).ConfigureAwait(false)
            ?? $"The user story with id {id} was not found. Make sure it is one of the available stories.";
    }

    private static string Normalize(string id)
    {
        return id.StartsWith('#')
            ? id[1..]
            : id;
    }
}
