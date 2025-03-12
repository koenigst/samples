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
    public async Task SearchGenerated(ModelId id)
    {
        Given_Model(id);
        Given_Prompt_Initial();
        await When_Model_GetResponse();
        Then_Response_ContainsSearch();
    }

    [Theory]
    [MemberData(nameof(Models))]
    public async Task SearchResultIncorporated(ModelId id)
    {
        Given_Model(id);
        Given_Prompt_WithSearchResult();
        await When_Model_GetResponse();
        Then_Response_ContainsSearchResult();
    }

    #region implementation

    private const string SearchInstructions =
        """
        If the user asks a question you search for additional information.
        If you already have additional information for this question no search is necessary.
        
        You can search for additional information on a topic by adding a 
        leading <|search_start|> followed by a very short summary of the
        user question and then <|search_end|>.
        Stop output after <|search_end|>.
        """;

    private void Given_Prompt_Initial()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Instructions, SearchInstructions));
        InferenceContext.Parts.Add(new(PromptPartType.Request, "What temperature is boiling water?"));
    }

    private void Given_Prompt_WithSearchResult()
    {
        const string question = "How many legs does a Hill Giant have?";
        const string instructionsWithResult =
            $"""
             {SearchInstructions}
             
             Question:
             {question}
             Additional information:
             A Hill Giant is a huge creature.
             It has fifteen arms, 165 legs, and three heads.
             It lives in caves and simple huts.
             """;

        InferenceContext.Parts.Add(new(PromptPartType.Instructions, instructionsWithResult));
        InferenceContext.Parts.Add(new(PromptPartType.Request, question));
    }

    private void Then_Response_ContainsSearch()
    {
        Assert.Matches(Helper_CreateSearchRegex(), Response);
    }

    private void Then_Response_ContainsSearchResult()
    {
        Assert.Contains("165 legs", Response, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("arms", Response, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("heads", Response, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotMatch(Helper_CreateSearchRegex(), Response);
    }

    [GeneratedRegex(@"<\|search_start\|>(?<Query>.+)<\|search_end\|>", RegexOptions.Singleline)]
    private static partial Regex Helper_CreateSearchRegex();

    #endregion
}
