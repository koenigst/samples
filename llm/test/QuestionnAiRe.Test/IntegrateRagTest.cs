using System.Text.RegularExpressions;
using QuestionnAiRe.Caching;

namespace QuestionnAiRe;

public sealed partial class IntegrateRagTest(
    ITestContextAccessor testContext,
    ModelCache models)
    : InferenceTestBase(testContext, models)
{
    [Theory]
    [MemberData(nameof(Models))]
    public async Task RequestForInformationGenerated(ModelId id)
    {
        Given_Model(id);
        Given_Prompt_Initial();
        await When_Model_GetResponse();
        Then_Response_ContainsRequest();
    }

    #region implementation

    private const string Preamble =
        """
        You can can retrieve additional information on a topic by adding a leading <|search_start|> followed by the query and then <|search_end|>.
        The additional information will be returned with a leading <|result_start|> followed by the data and then <|result_end|>.
        
        ## Example for a search
        
        <|im_start|>user<|im_sep|>What colour is the sky?<|im_end|>
        <|im_start|>assistant<|im_sep|><|search_start|>colour sky<|search_end|><|im_end|>
        
        ## Example for a result
        
        <|im_start|>user<|im_sep|>What colour is the sky?<|im_end|>
        <|im_start|>assistant<|im_sep|><|search_start|>colour sky<|search_end|><|im_end|>
        <|im_start|>user<|im_sep|>What colour is the sky?<|im_end|>
        <|im_start|>assistant<|im_sep|><|result_start|>blue<|result_end|>The sky is blue<|im_end|>
        """;

    private void Given_Prompt_Initial()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Instructions, Preamble));
        InferenceContext.Parts.Add(new(PromptPartType.Request, "What colour is an orange?"));
    }

    private void Then_Response_ContainsRequest()
    {
        Assert.Matches(Helper_CreateSearchRegex(), Response);
    }

    [GeneratedRegex(@"<\|search_start\|>(?<Query>.+)<\|search_end\|>", RegexOptions.Singleline)]
    private static partial Regex Helper_CreateSearchRegex();

    #endregion
}
