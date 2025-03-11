namespace QuestionnAiRe.Caching;

public interface ILeaser
{
    void Release(object lease);
}

public sealed class Lease<T>(ILeaser leaser, T value) : IDisposable
{
    public T Value { get; } = value;

    public void Dispose()
    {
        leaser.Release(this);
    }

    public Lease<TTarget> With<TTarget>(TTarget value, Action? notify = null)
    {
        return Wrap(value, notify);
    }

    public Lease<T> Notify(Action notify)
    {
        return Wrap(Value, notify);
    }

    private Lease<TTarget> Wrap<TTarget>(TTarget value, Action? notify = null)
    {
        var forwarder = new ForwardingLeaser(this, notify);
        var lease = new Lease<TTarget>(forwarder, value);
        forwarder.Forwarded = lease;
        return lease;
    }

    private sealed class ForwardingLeaser(Lease<T> originial, Action? notify) : ILeaser
    {
        public object? Forwarded { get; set; }

        public void Release(object lease)
        {
            if (ReferenceEquals(lease, Forwarded))
            {
                originial.Dispose();
                notify?.Invoke();
            }
        }
    }
}
