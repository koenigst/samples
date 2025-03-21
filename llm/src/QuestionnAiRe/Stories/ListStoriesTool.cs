using System.Collections.Immutable;
using QuestionnAiRe.Tools;

namespace QuestionnAiRe.Stories;

public sealed class ListStoriesTool(StoriesRepository repository) : Tool, IDescribedTool
{
    public static ToolDescription Description => new()
    {
        Name = "list_stories",
        Description = "Retrieves summaries for all user stories that are available for discussion.",
        Parameters = ImmutableDictionary<string, ToolParameterDescription>.Empty,
    };

    public override async ValueTask<string> ExecuteAsync(ToolCall input, CancellationToken cancellationToken)
    {
        var stories = await repository.GetAll().ToArrayAsync(cancellationToken).ConfigureAwait(false);

        return string.Join("\n\n", stories);
    }
}
