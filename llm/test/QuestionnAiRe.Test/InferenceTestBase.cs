using InjectedTests;
using Microsoft.Extensions.Logging;
using QuestionnAiRe.Abstractions;
using QuestionnAiRe.Caching;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Utilities;

namespace QuestionnAiRe;

public abstract class InferenceTestBase(
    ITestContextAccessor testContext,
    ITestOutputHelper output,
    ModelCache models)
    : IAsyncDisposable
{
    #region state

    protected ServiceProviderBootstrapper Bootstrapper { get; } = new ServiceProviderBootstrapper()
        .ConfigureServices(s => s.AddInference())
        .ConfigureTestLogger(output);

    protected InferenceContext InferenceContext { get; } = new()
    {
        MaxTokens = 256,
    };

    protected string Response { get; private set; }

    protected CancellationToken ContextToken => testContext.Current.CancellationToken;

    private Inferer Inferer => Bootstrapper.GetRequiredService<Inferer>();
    private ILogger<InferenceTestBase> Logger => Bootstrapper.GetRequiredService<ILogger<InferenceTestBase>>();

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
            .Infer(InferenceContext)
            .AggregateAsync((l, r) => l + r, ContextToken)
            .ConfigureAwait(false);

        Logger.LogInformation(Response);
    }

    #endregion
}
