using QuestionnAiRe.Caching;

namespace QuestionnAiRe;

public sealed class SimpleResponseTest
{
    #region state

    private readonly ITestContextAccessor _testContext;
    private readonly ModelCache _models;

    private readonly InferenceContext _inferenceContext = new()
    {
        MaxTokens = 256,
    };

    private string _response;

    private CancellationToken ContextToken => _testContext.Current.CancellationToken;

    #endregion

    #region lifecycle

    public SimpleResponseTest(ITestContextAccessor testContext, ModelCache models)
    {
        _testContext = testContext;
        _models = models;
    }

    #endregion

    [Theory]
    [InlineData(ModelId.Small)]
    [InlineData(ModelId.Medium)]
    public async Task PrintLoremIpsum(ModelId id)
    {
        Given_Prompt_ForLorem();
        await When_Model_GetResponse(id);
        Then_Response_ContainsLorem();
    }

    #region implementation

    private void Given_Prompt_ForLorem()
    {
        _inferenceContext.Parts = [new(PromptPartType.Request, "Write 2 sentences of lorem ipsum")];
    }

    private async Task When_Model_GetResponse(ModelId id)
    {
        using var lease = await _models.RequestInfererAsync(id).ConfigureAwait(false);

        _response = await lease.Value
            .InferAsync(_inferenceContext)
            .AggregateAsync((l, r) => l + r, ContextToken)
            .ConfigureAwait(false);
    }

    private void Then_Response_ContainsLorem()
    {
        Assert.Contains("lorem ipsum dolor", _response, StringComparison.OrdinalIgnoreCase);
    }

    #endregion
}
