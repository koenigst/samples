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

    private const string SearchInstructions =
        """
        If the user asks a question do not answer it.
        Instead search for additional information.
        You can search for additional information on a topic by adding a 
        leading <|search_start|> followed by the user question and then <|search_end|>.
        Stop output after <|search_end|> by adding an <|im_end|>.
        
        Here are some examples of searches:
        
        ## Example 1
        
        <|im_start|>user<|im_sep|>What colour is the sky?<|im_end|>
        <|im_start|>assistant<|im_sep|><|search_start|>What colour is the sky?<|search_end|><|im_end|>
        
        ## Example 2
        
        <|im_start|>user<|im_sep|>What time is it now?<|im_end|>
        <|im_start|>assistant<|im_sep|><|search_start|>What time is it now?<|search_end|><|im_end|>
        """;

    private void Given_Prompt_Initial()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Instructions, SearchInstructions));
        InferenceContext.Parts.Add(new(PromptPartType.Request, "What temperature is boiling water?"));
    }

    private void Then_Response_ContainsRequest()
    {
        Assert.Matches(Helper_CreateSearchRegex(), Response);
    }

    [GeneratedRegex(@"<\|search_start\|>(?<Query>.+)<\|search_end\|>", RegexOptions.Singleline)]
    private static partial Regex Helper_CreateSearchRegex();

    #endregion
}
