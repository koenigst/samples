using System.Text.RegularExpressions;
using QuestionnAiRe.Caching;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe;

public sealed partial class IntegrateToolsTest(
    ITestContextAccessor testContext,
    ModelCache models)
    : InferenceTestBase(testContext, models)
{
    [Theory]
    [MemberData(nameof(ModelsWithTools))]
    public async Task ToolCallGenerated(ModelId id)
    {
        Given_Model(id);
        Given_Prompt_Initial();
        await When_Model_GetResponse();
        Then_Response_ContainsSearch();
    }

    [Theory]
    [MemberData(nameof(ModelsWithTools))]
    public async Task ToolResultIncorporated(ModelId id)
    {
        Given_Model(id);
        Given_Prompt_WithSearchResult();
        await When_Model_GetResponse();
        Then_Response_ContainsSearchResult();
    }

    [Theory]
    [MemberData(nameof(ModelsWithTools))]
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
        You are an assistant that uses the provided tools.
        """;

    private static ToolDescription CreatureSearch => new()
    {
        Name = "search_creature",
        Description = "Searches for additional information about creatures such as animals and fantasy beeing.",
        Parameters = new Dictionary<string, ToolParameterDescription>
        {
            { "name", ToolParameterDescription.Create<string>("The name of the creature.") },
        },
    };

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
        InferenceContext.Tools = [CreatureSearch,];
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
