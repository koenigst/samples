using System.Collections.Concurrent;
using LLama;
using LLama.Common;
using LLama.Native;

[assembly: AssemblyFixture(typeof(QuestionnAiRe.ModelCache))]

namespace QuestionnAiRe;

public interface ILease<out T> : IDisposable
{
    T Value { get; }
}

public sealed class ModelCache : IDisposable, IAsyncLifetime
{
    private readonly SemaphoreSlim _semaphore = new(0);
    private readonly CancellationTokenSource _cancellation = new();
    private readonly ConcurrentDictionary<ModelId, ConcurrentQueue<TaskCompletionSource<ILease<IInferer>>>> _requests = new();
    private readonly ConcurrentDictionary<object, object> _lease = new(ReferenceEqualityComparer.Instance);
    private readonly Task _execution;

    public ModelCache()
    {
        NativeLibraryConfig.All.WithLogCallback((_, s) => { TestContext.Current.TestOutputHelper?.Write(s); });

        _execution = ExecuteAsync();
    }

    public Task<ILease<IInferer>> CreateInfererAsync(ModelId id)
    {
        var source = new TaskCompletionSource<ILease<IInferer>>();
        _requests.GetOrAdd(id, _ => new()).Enqueue(source);
        _semaphore.Release();
        return source.Task;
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
        _cancellation.Dispose();
        _semaphore.Dispose();
    }

    private static ContextContainer CreateContext(ModelId id)
    {
        var path = id switch
        {
            ModelId.Small => FilePaths.GetModel("model_small.gguf"),
            ModelId.Medium => FilePaths.GetModel("model_medium.gguf"),
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown value."),
        };

        var parameters = new ModelParams(path)
        {
            GpuLayerCount = -1,
        };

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

    private static IInferer CreateInfererFrom(ContextContainer container)
    {
        return container.Id switch
        {
            ModelId.Small => new WizardLmInferer(container.Context),
            ModelId.Medium => new PhiInferer(container.Context),
            var id => throw new InvalidOperationException($"Unknown value {id}."),
        };
    }

    private async Task ExecuteAsync()
    {
        ContextContainer? current = null;
        try
        {
            while (true)
            {
                await _semaphore.WaitAsync(_cancellation.Token).ConfigureAwait(false);

                TaskCompletionSource<ILease<IInferer>>? source = null;

                if (current?.Id is { } existingId &&
                    _requests.TryGetValue(existingId, out var queue) &&
                    queue.TryDequeue(out var existingSource))
                {
                    source = existingSource;
                }
                else if (_lease.IsEmpty && TryGetRequest() is var (newId, newSource))
                {
                    current?.Dispose();
                    current = CreateContext(newId);
                    source = newSource;
                }

                if (source is { } resultSource &&
                    current is { } resultContext)
                {
                    var lease = new InfererLease(this, CreateInfererFrom(resultContext));
                    _lease.TryAdd(lease, lease);
                    resultSource.TrySetResult(lease);
                }
            }
        }
        finally
        {
            current?.Dispose();
        }
    }

    private (ModelId, TaskCompletionSource<ILease<IInferer>>)? TryGetRequest()
    {
        foreach (var request in _requests)
        {
            if (request.Value.TryDequeue(out var source))
            {
                return (request.Key, source);
            }
        }

        return null;
    }

    private void Release(object lease)
    {
        _lease.TryRemove(lease, out _);
        _semaphore.Release();
    }

    private sealed class ContextContainer(ModelId id, LLamaWeights weights, LLamaContext context) : IDisposable
    {
        public ModelId Id { get; } = id;
        public LLamaContext Context { get; } = context;

        public void Dispose()
        {
            Context.Dispose();
            weights.Dispose();
        }
    }

    private sealed class InfererLease(ModelCache cache, IInferer value) : ILease<IInferer>
    {
        public IInferer Value { get; } = value;

        public void Dispose()
        {
            cache.Release(this);
        }
    }
}

public enum ModelId
{
    Small,
    Medium,
}
