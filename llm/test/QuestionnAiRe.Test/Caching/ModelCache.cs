using System.Collections.Concurrent;
using LLama;
using LLama.Abstractions;
using Microsoft.Extensions.Logging;
using QuestionnAiRe.Abstractions;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Utilities;

[assembly: AssemblyFixture(typeof(QuestionnAiRe.Caching.ModelCache))]

namespace QuestionnAiRe.Caching;

public abstract class InfererProvider
{
    public abstract Inferer Inferer { get; }
}

public sealed class ModelCache : IAsyncDisposable
{
    private readonly ConcurrentDictionary<ModelId, ConcurrentQueue<ConstrainedExchange<ModelId, ModelContainer>>> _exchanges = new();
    private readonly ConstrainedContainer<ModelContainer> _container = new();
    private readonly CancellationTokenSource _cancellation = new();
    private readonly ConstrainedRequestProcessor<ModelId, ModelContainer> _processor;
    private readonly Task _execution;

    public ModelCache()
    {
        _processor = new(new ModelExchangeHandler(this));
        _execution = Task.Run(() => _processor.ProcessAsync(_cancellation.Token));
    }

    public async Task<Lease<InfererProvider>> RequestAsync(ModelId id)
    {
        var lease = await _processor.RequestAsync(id).ConfigureAwait(false);
        return lease.With<InfererProvider>(lease.Value);
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await _cancellation.CancelAsync().ConfigureAwait(false);
            await _execution.ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            _processor.Dispose();
            _container.TryLease()!.Value?.Dispose();
            _cancellation.Dispose();
        }
    }

    private void Enqueue(ConstrainedExchange<ModelId, ModelContainer> exchange)
    {
        _exchanges.GetOrAdd(exchange.Request, _ => new()).Enqueue(exchange);
    }

    private void TrySatisfyRequest()
    {
        if (_container.TryLease() is not { } lease)
        {
            return;
        }

        if (TryGetExchange(lease.Value?.Id) is not { } exchange)
        {
            lease.Dispose();
            return;
        }

        if (lease.Value is null || lease.Value.Id != exchange.Request)
        {
            lease.Value?.Dispose();

            ModelContainer model;
            try
            {
                model = CreateModel(exchange.Request);
            }
            catch (Exception e)
            {
                exchange.ResponseSource.SetException(e);
                return;
            }

            lease = _container.Replace(lease, model);
        }

        exchange.ResponseSource.SetResult(lease);
    }

    private ConstrainedExchange<ModelId, ModelContainer>? TryGetExchange(ModelId? id)
    {
        var queues = _exchanges.Values.AsEnumerable();

        if (id is { } preferredId &&
            _exchanges.TryGetValue(preferredId, out var preferredQueue))
        {
            queues = queues.Prepend(preferredQueue);
        }

        foreach (var queue in queues)
        {
            if (queue.TryDequeue(out var exchange))
            {
                return exchange;
            }
        }

        return null;
    }

    private static ModelContainer CreateModel(ModelId id)
    {
        var services = new ServiceCollection();
        services.TryAddSingleton(id.GetSyntax());
        services.TryAddSingleton<ILLamaExecutor, StatelessExecutor>();
        services.AddInference();
        services.AddLogging(b => b.ClearProviders().AddProvider(StaticLogger.Provider));
        services.Configure<ModelOptions>(o => o.ModelName = id.GetModelName());
        return new(id, services.BuildServiceProvider(true));
    }

    private sealed class ModelExchangeHandler(ModelCache cache) : ConstrainedExchangeHandler<ModelId, ModelContainer>
    {
        public override void Handle(ConstrainedExchange<ModelId, ModelContainer> exchange)
        {
            cache.Enqueue(exchange);
            HandleTrigger();
        }

        public override void HandleTrigger()
        {
            cache.TrySatisfyRequest();
        }
    }

    private sealed class ModelContainer(ModelId id, ServiceProvider services) : InfererProvider, IDisposable
    {
        public ModelId Id { get; } = id;
        public override Inferer Inferer => services.GetRequiredService<Inferer>();

        public void Dispose()
        {
            services.Dispose();
        }
    }
}
