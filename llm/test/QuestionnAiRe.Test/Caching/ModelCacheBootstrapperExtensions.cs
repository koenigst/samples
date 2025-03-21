using InjectedTests;
using InjectedTests.Abstractions;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Syntax;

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
            .RemoveAll<Inferer>()
            .RemoveAll<PromptSyntaxProvider>();

        services.TryAddTransient<Inferer>(_ => new LazyInferer(modelCache, id));

        return services;
    }

    private sealed class LazyInferer(ModelCache modelCache, ModelId id) : Inferer, IAsyncDisposable
    {
        private const string DisposedState = "disposed";
        private volatile object? _state;

        public override IAsyncEnumerable<string> Infer(InferenceContext context)
        {
            return AsyncEnumerableEx.Defer(() => InferCoreAsync(context));
        }

        public async ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _state, DisposedState) is Lazy<Task<Lease<InfererProvider>>> requestCache)
            {
                var lease = await requestCache.Value.ConfigureAwait(false);
                lease.Dispose();
            }
        }

        private async Task<IAsyncEnumerable<string>> InferCoreAsync(InferenceContext context)
        {
            var inferer = await EnsureInnerAsync().ConfigureAwait(false);
            return inferer.Infer(context);
        }

        private async Task<Inferer> EnsureInnerAsync()
        {
            var result = SwitchState(_state, CreateRequest);
            var lease = await result.Value.ConfigureAwait(false);
            return lease.Value.Inferer;
        }

        private Lazy<Task<Lease<InfererProvider>>> CreateRequest()
        {
            var requestCache = new Lazy<Task<Lease<InfererProvider>>>(() => modelCache.RequestAsync(id));
            var replaced = Interlocked.CompareExchange(ref _state, requestCache, null);
            return SwitchState(replaced, () => requestCache);
        }

        private static Lazy<Task<Lease<InfererProvider>>> SwitchState(object? state, Func<Lazy<Task<Lease<InfererProvider>>>> initialize)
        {
            return state switch
            {
                Lazy<Task<Lease<InfererProvider>>> current => current,
                null => initialize(),
                DisposedState => throw new ObjectDisposedException(nameof(LazyInferer)),
                _ => throw new InvalidOperationException($"Unknown state: {state}."),
            };
        }
    }
}
