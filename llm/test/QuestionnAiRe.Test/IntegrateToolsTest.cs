using System.Text.Json;
using System.Text.RegularExpressions;
using LLama;
using LLama.Native;
using LLama.Sampling;
using QuestionnAiRe.Caching;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe;

public sealed partial class IntegrateToolsTest(
    ITestContextAccessor testContext,
    ModelCache models)
    : InferenceTestBase(testContext, models)
{
    #region state

    private const string SearchInstructions = "You are a kind and helpfull assistant that uses the provided tools.";
    private const string Question = "How many legs does a Hill Giant have?";
    private const string CreatureSearchFunctionName = "search_creature";
    private const string CreatureSearchNameParameterName = "name";

    private static ToolDescription CreatureSearch => new()
    {
        Name = CreatureSearchFunctionName,
        Description = "Searches for additional information about creatures such as animals and fantasy beeing.",
        Parameters = new Dictionary<string, ToolParameterDescription>
        {
            { CreatureSearchNameParameterName, ToolParameterDescription.Create<string>("The name of the creature.") },
        },
    };

    #endregion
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
        Given_Prompt_WithToolResult();
        await When_Model_GetResponse();
        Then_Response_ContainsSearchResult();
    }

    #region implementation

    private void Given_Prompt_Initial()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Instructions, SearchInstructions));
        InferenceContext.Parts.Add(new(PromptPartType.Request, Question));
        InferenceContext.Tools = [CreatureSearch,];
    }

    private void Given_Prompt_WithToolResult()
    {
        InferenceContext.Parts.Add(new(PromptPartType.Instructions, SearchInstructions));
        InferenceContext.Parts.Add(new(PromptPartType.Request, Question));
        InferenceContext.Tools = [CreatureSearch,];
    }

    private void When_Prompt_AddSearchResult()
    {
    }

    private void Then_Response_ContainsSearch()
    {
        var calls = JsonSerializer.Deserialize<IReadOnlyList<ToolCall>>(Response);
        var call = Assert.Single(calls);
        Assert.Multiple(
            () => Assert.Equal(CreatureSearchFunctionName, call.Name),
            () => Assert.Equal("Hill Giant", Assert.IsType<JsonElement>(Assert.Contains(CreatureSearchNameParameterName, call.Parameters)).Deserialize<string>(), StringComparer.OrdinalIgnoreCase));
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
