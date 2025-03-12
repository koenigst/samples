namespace QuestionnAiRe.Caching;

public sealed class ConstrainedContainer<T> : ILeaser
    where T: class
{
    private object _current = new Unleased(null);

    public Lease<T?>? TryLease()
    {
        while (true)
        {
            if (Volatile.Read(ref _current) is not Unleased unleased)
            {
                return null;
            }

            var lease = new Lease<T?>(this, unleased.Value);
            var replaced = Interlocked.CompareExchange(ref _current, lease, unleased);

            if (ReferenceEquals(replaced, unleased))
            {
                return lease;
            }
        }
    }

    public Lease<T?> Replace(Lease<T?> current, T? value)
    {
        var updated = new Lease<T?>(this, value);
        var replaced = Interlocked.CompareExchange(ref _current, updated, current);

        return ReferenceEquals(replaced, current)
            ? updated
            : throw new InvalidOperationException("Cannot change the value with an old lease.");
    }

    void ILeaser.Release(object lease)
    {
        if (lease is Lease<T?> { Value: var value, })
        {
            Interlocked.CompareExchange(ref _current, new Unleased(value), lease);
        }
    }

    private sealed record Unleased(T? Value);
}
