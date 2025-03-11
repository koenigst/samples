using System.Collections.Concurrent;

namespace QuestionnAiRe.Caching;

public sealed class ConstrainedRequestProcessor<TRequest, TValue>(
    IConstrainedExchangeHandler<TRequest, TValue> handler)
    : IDisposable
    where TValue : class
{
    private readonly SemaphoreSlim _semaphore = new(0);
    private readonly ConcurrentQueue<ConstrainedExchange<TRequest, TValue>> _exchanges = new();

    public async Task<Lease<TValue>> RequestAsync(TRequest request)
    {
        var exchange = new ConstrainedExchange<TRequest, TValue>(request, new());
        _exchanges.Enqueue(exchange);
        _semaphore.Release();
        var lease = await exchange.ResponseSource.Task.ConfigureAwait(false);
        return lease.Notify(() => _semaphore.Release());
    }

    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);

            if (_exchanges.TryDequeue(out var exchange))
            {
                handler.Handle(exchange);
            }
            else
            {
                handler.HandleTrigger();
            }
        }
    }

    public void Dispose()
    {
        _semaphore.Dispose();
    }
}
