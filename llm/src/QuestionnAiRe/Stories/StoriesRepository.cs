namespace QuestionnAiRe.Stories;

public sealed class StoriesRepository
{
    public IAsyncEnumerable<string> GetAll()
    {
        return AsyncEnumerable.Empty<string>();
    }

    public async ValueTask<string?> TryGetAsync(string id, CancellationToken cancellationToken)
    {
        return null;
    }
}
