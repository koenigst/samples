using System.Collections.Concurrent;
using LLama;
using LLama.Native;
using QuestionnAiRe.Inference;

[assembly: AssemblyFixture(typeof(QuestionnAiRe.Caching.ModelCache))]

namespace QuestionnAiRe.Caching;

public sealed class ModelCache : IDisposable, IAsyncLifetime
{
    private readonly CancellationTokenSource _cancellation = new();
    private readonly ModelExchangeHandler _handler;
    private readonly ConstrainedRequestProcessor<ModelId, ContextContainer> _processor;
    private readonly Task _execution;

    public ModelCache()
    {
        var libraryPath = Path.GetFullPath(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "llm/library",
            "llama.dll"));

        NativeLibraryConfig.LLama.WithLibrary(libraryPath);
        NativeLibraryConfig.All.WithLogCallback((l, s) => { if (l > LLamaLogLevel.Debug) { TestContext.Current.TestOutputHelper?.Write(s); } });

        _handler = new();
        _processor = new(_handler);
        _execution = Task.Run(() => _processor.ProcessAsync(_cancellation.Token));
    }

    public async Task<Lease<IInferer>> RequestInfererAsync(ModelId id)
    {
        var lease = await _processor.RequestAsync(id).ConfigureAwait(false);
        var inferer = lease.Value.Id.CreateInferer(lease.Value.Weights, lease.Value.Context);
        return lease.With(inferer);
    }

    public ValueTask InitializeAsync()
    {
        return ValueTask.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        await _cancellation.CancelAsync().ConfigureAwait(false);
        try
        {
            await _execution.ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        _processor.Dispose();
        _handler.Dispose();
        _cancellation.Dispose();
    }

    private static ContextContainer CreateContext(ModelId id)
    {
        var parameters = id.ToParams();
        var weights = LLamaWeights.LoadFromFile(parameters);
        try
        {
            return new(id, weights, weights.CreateContext(parameters));
        }
        catch
        {
            weights.Dispose();
            throw;
        }
    }

    private sealed class ModelExchangeHandler : IConstrainedExchangeHandler<ModelId, ContextContainer>, IDisposable
    {
        private readonly ConcurrentDictionary<ModelId, ConcurrentQueue<ConstrainedExchange<ModelId, ContextContainer>>> _exchanges = new();
        private readonly ConstrainedContainer<ContextContainer> _container = new();

        public void Handle(ConstrainedExchange<ModelId, ContextContainer> exchange)
        {
            _exchanges.GetOrAdd(exchange.Request, _ => new()).Enqueue(exchange);
            HandleTrigger();
        }

        public void HandleTrigger()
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
                var context = CreateContext(exchange.Request);
                lease = _container.Replace(lease, context);
            }

            exchange.ResponseSource.SetResult(lease);
        }

        public void Dispose()
        {
            _container.TryLease()!.Value?.Dispose();
        }

        private ConstrainedExchange<ModelId, ContextContainer>? TryGetExchange(ModelId? id)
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
    }

    private sealed class ContextContainer(ModelId id, LLamaWeights weights, LLamaContext context) : IDisposable
    {
        public ModelId Id { get; } = id;
        public LLamaWeights Weights { get; } = weights;
        public LLamaContext Context { get; } = context;

        public void Dispose()
        {
            Context.Dispose();
            Weights.Dispose();
        }
    }
}
