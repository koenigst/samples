using InjectedTests;
using QuestionnAiRe.Caching;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe;

public abstract class InferenceTestBase(
    ITestContextAccessor testContext,
    ITestOutputHelper output,
    ModelCache models)
    : IAsyncDisposable
{
    #region state

    protected ServiceProviderBootstrapper Bootstrapper { get; } = new ServiceProviderBootstrapper()
        .ConfigureServices(s => s.AddInference());

    protected InferenceContext InferenceContext { get; } = new()
    {
        MaxTokens = 256,
    };

    protected string Response { get; private set; }

    protected CancellationToken ContextToken => testContext.Current.CancellationToken;

    private IInferer Inferer => Bootstrapper.GetRequiredService<IInferer>();

    #endregion

    #region theory data

    public static IEnumerable<TheoryDataRow<ModelId>> Models =>
    [
        ModelId.MediumInstruct,
    ];

    public static IEnumerable<TheoryDataRow<ModelId>> ModelsWithTools =>
    [
        ModelId.MediumInstruct,
    ];

    #endregion

    #region lifecycle

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return DisposeAsync(true);
    }

    protected virtual ValueTask DisposeAsync(bool disposing)
    {
        return disposing
            ? Bootstrapper.DisposeAsync()
            : ValueTask.CompletedTask;
    }

    #endregion

    #region implementation

    protected void Given_Model(ModelId id)
    {
        Bootstrapper.ConfigureModelCache(models, id);
    }

    protected async Task When_Model_GetResponse()
    {
        Response = await Inferer
            .InferAsync(InferenceContext)
            .AggregateAsync((l, r) => l + r, ContextToken)
            .ConfigureAwait(false);

        output.WriteLine(Response);
    }

    #endregion
}
