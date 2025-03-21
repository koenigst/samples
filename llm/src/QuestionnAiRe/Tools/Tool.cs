namespace QuestionnAiRe.Tools;

public interface IDescribedTool
{
    static abstract ToolDescription Description { get; }
}

public abstract class Tool
{
    public abstract ValueTask<string> ExecuteAsync(ToolCall input, CancellationToken cancellationToken);
}
