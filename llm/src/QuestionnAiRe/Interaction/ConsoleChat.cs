namespace QuestionnAiRe.Interaction;

public sealed class ConsoleChat(Agent agent)
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await PrintAsync(agent.Initialize(), cancellationToken).ConfigureAwait(false);
        while (Console.ReadLine() is { } line)
        {
            await PrintAsync(agent.Submit(line), cancellationToken).ConfigureAwait(false);
        }
    }

    private static async Task PrintAsync(IAsyncEnumerable<string> fragments, CancellationToken cancellationToken)
    {
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        await foreach (var fragment in fragments.ConfigureAwait(false).WithCancellation(cancellationToken))
        {
            Console.Write(fragment);
        }

        Console.ResetColor();
        PrintPrompt();
    }

    private static void PrintPrompt()
    {
        if (Console.CursorLeft > 0)
        {
            Console.WriteLine();
        }

        Console.Write('>');
    }
}
