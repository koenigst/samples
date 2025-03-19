using InjectedTests;
using InjectedTests.Abstractions;
using LLama;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe.Caching;

public static class ModelCacheBootstrapperExtensions
{
    public static T ConfigureModelCache<T>(this T bootstrapper, ModelCache modelCache, ModelId id)
        where T : IConfigurableBootstrapper
    {
        return bootstrapper.ConfigureServices<T>(s => s.AddModelCache(modelCache, id));
    }

    public static IServiceCollection AddModelCache(this IServiceCollection services, ModelCache modelCache, ModelId id)
    {
        services
            .RemoveAll<IInferer>()
            .RemoveAll<IPromptSyntaxProvider>();

        services.TryAddTransient<IInferer>(_ => new LazyInferer(modelCache, id));

        return services;
    }

    private sealed class LazyInferer(ModelCache modelCache, ModelId id) : IInferer, IAsyncDisposable
    {
        private const string DisposedState = "disposed";
        private volatile object? _state;

        public IAsyncEnumerable<string> InferAsync(InferenceContext context)
        {
            return AsyncEnumerableEx.Defer(() => InferCoreAsync(context));
        }

        public async ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _state, DisposedState) is Lazy<Task<Lease<CachedModel>>> requestCache)
            {
                var lease = await requestCache.Value.ConfigureAwait(false);
                lease.Dispose();
            }
        }

        private async Task<IAsyncEnumerable<string>> InferCoreAsync(InferenceContext context)
        {
            var inferer = await EnsureInnerAsync().ConfigureAwait(false);
            return inferer.InferAsync(context);
        }

        private async Task<IInferer> EnsureInnerAsync()
        {
            var result = SwitchState(_state, CreateRequest);
            var lease = await result.Value.ConfigureAwait(false);
            return new LlamaInferer(new StatelessExecutor(lease.Value.Weights, lease.Value.Parameters), id.GetSyntax());
        }

        private Lazy<Task<Lease<CachedModel>>> CreateRequest()
        {
            var requestCache = new Lazy<Task<Lease<CachedModel>>>(() => modelCache.RequestAsync(id));
            var replaced = Interlocked.CompareExchange(ref _state, requestCache, null);
            return SwitchState(replaced, () => requestCache);
        }

        private static Lazy<Task<Lease<CachedModel>>> SwitchState(object? state, Func<Lazy<Task<Lease<CachedModel>>>> initialize)
        {
            return state switch
            {
                Lazy<Task<Lease<CachedModel>>> current => current,
                null => initialize(),
                DisposedState => throw new ObjectDisposedException(nameof(LazyInferer)),
                _ => throw new InvalidOperationException($"Unknown state: {state}."),
            };
        }
    }
}
