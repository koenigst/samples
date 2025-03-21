using QuestionnAiRe.Abstractions;
using QuestionnAiRe.Caching;

namespace QuestionnAiRe;

public sealed class SimpleResponseTest(
    ITestContextAccessor testContext,
    ITestOutputHelper output,
    ModelCache models)
    : InferenceTestBase(testContext, output, models)
{
    [Theory]
    [MemberData(nameof(Models))]
    public async Task PrintLoremIpsum(ModelId id)
    {
        Given_Model(id);
        Given_Prompt_ForLorem();
        await When_Model_GetResponse();
        Then_Response_ContainsLorem();
    }

    #region implementation

    private void Given_Prompt_ForLorem()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Request, "Write 2 sentences of lorem ipsum"));
    }

    private void Then_Response_ContainsLorem()
    {
        Assert.Contains("lorem ipsum dolor", Response, StringComparison.OrdinalIgnoreCase);
    }

    #endregion
}
