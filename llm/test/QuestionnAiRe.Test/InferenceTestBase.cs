using QuestionnAiRe.Caching;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe;

public abstract class InferenceTestBase(
    ITestContextAccessor testContext,
    ModelCache models)
    : IDisposable
{
    #region state

    private ModelId _id;
    private Lease<IInferer>? _lease;

    protected InferenceContext InferenceContext { get; } = new()
    {
        MaxTokens = 256,
    };

    protected string Response { get; private set; }

    protected CancellationToken ContextToken => testContext.Current.CancellationToken;

    #endregion

    #region theory data

    public static IEnumerable<TheoryDataRow<ModelId>> Models =>
    [
        ModelId.Medium,
        ModelId.MediumInstruct,
    ];

    public static IEnumerable<TheoryDataRow<ModelId>> ModelsWithTools =>
    [
        ModelId.MediumInstruct,
    ];

    #endregion

    #region lifecycle

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _lease?.Dispose();
        }
    }

    #endregion

    #region implementation

    protected void Given_Model(ModelId id)
    {
        _id = id;
    }

    protected async Task When_Model_GetResponse()
    {
        var inferer = await Helper_EnsureInferer().ConfigureAwait(false);

        Response = await inferer
            .InferAsync(InferenceContext)
            .AggregateAsync((l, r) => l + r, ContextToken)
            .ConfigureAwait(false);

        testContext.Current.TestOutputHelper?.WriteLine(Response);
    }

    protected async ValueTask<IInferer> Helper_EnsureInferer()
    {
        _lease ??= await models.RequestInfererAsync(_id).ConfigureAwait(false);
        return _lease.Value;
    }

    #endregion
}
