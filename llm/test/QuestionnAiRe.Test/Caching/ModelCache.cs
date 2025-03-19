using System.Collections.Concurrent;
using LLama;
using LLama.Abstractions;
using LLama.Native;
using QuestionnAiRe.Inference;

[assembly: AssemblyFixture(typeof(QuestionnAiRe.Caching.ModelCache))]

namespace QuestionnAiRe.Caching;

public interface IInfererProvider
{
    IInferer Inferer { get; }
}

public sealed class ModelCache : IDisposable, IAsyncLifetime
{
    private readonly CancellationTokenSource _cancellation = new();
    private readonly ModelExchangeHandler _handler;
    private readonly ConstrainedRequestProcessor<ModelId, ModelContainer> _processor;
    private readonly Task _execution;

    public ModelCache()
    {
        var libraryPath = Path.GetFullPath(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "llm/library",
            "llama.dll"));

        NativeLibraryConfig.LLama.WithLibrary(libraryPath);
        NativeLibraryConfig.All.WithLogCallback((l, s) => { if (l >= LLamaLogLevel.Info) { TestContext.Current.TestOutputHelper?.Write(s); } });

        _handler = new();
        _processor = new(_handler);
        _execution = Task.Run(() => _processor.ProcessAsync(_cancellation.Token));
    }

    public async Task<Lease<IInfererProvider>> RequestAsync(ModelId id)
    {
        var lease = await _processor.RequestAsync(id).ConfigureAwait(false);
        return lease.With<IInfererProvider>(lease.Value);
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

    private static ModelContainer CreateModel(ModelId id)
    {
        var services = new ServiceCollection();
        services.TryAddSingleton(id.GetSyntax());
        services.TryAddTransient<ILLamaExecutor, StatelessExecutor>();
        services.AddInference();
        services.Configure<ModelOptions>(o => o.ModelName = id.GetModelName());
        return new(id, services.BuildServiceProvider(true));
    }

    private sealed class ModelExchangeHandler : IConstrainedExchangeHandler<ModelId, ModelContainer>, IDisposable
    {
        private readonly ConcurrentDictionary<ModelId, ConcurrentQueue<ConstrainedExchange<ModelId, ModelContainer>>> _exchanges = new();
        private readonly ConstrainedContainer<ModelContainer> _container = new();

        public void Handle(ConstrainedExchange<ModelId, ModelContainer> exchange)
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
                var model = CreateModel(exchange.Request);
                lease = _container.Replace(lease, model);
            }

            exchange.ResponseSource.SetResult(lease);
        }

        public void Dispose()
        {
            _container.TryLease()!.Value?.Dispose();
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
    }

    private sealed class ModelContainer(ModelId id, ServiceProvider services) : IInfererProvider, IDisposable
    {
        public ModelId Id { get; } = id;
        public IInferer Inferer => services.GetRequiredService<IInferer>();

        public void Dispose()
        {
            services.Dispose();
        }
    }
}
