using System.Text.RegularExpressions;
using QuestionnAiRe.Caching;
using QuestionnAiRe.Inference;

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

    [Theory]
    [MemberData(nameof(Models))]
    public async Task MultiTurn(ModelId id)
    {
        Given_Model(id);
        Given_Prompt_Initial();
        await When_Model_GetResponse();
        When_Prompt_AddSearchResult();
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

    private const string Question = "How many legs does a Hill Giant have?";

    private const string InstructionsWithResult =
        $"""
         {SearchInstructions}

         Question:
         {Question}
         Additional information:
         A Hill Giant is a huge creature.
         It has fifteen arms, 165 legs, and three heads.
         It lives in caves and simple huts.
         """;

    private void Given_Prompt_Initial()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Instructions, SearchInstructions));
        InferenceContext.Parts.Add(new(PromptPartType.Request, Question));
    }

    private void Given_Prompt_WithSearchResult()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Instructions, InstructionsWithResult));
        InferenceContext.Parts.Add(new(PromptPartType.Request, Question));
    }

    private void When_Prompt_AddSearchResult()
    {
        InferenceContext.Parts[0] = new(PromptPartType.Instructions, InstructionsWithResult);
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
