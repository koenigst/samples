using System.Text.Json;
using QuestionnAiRe.Caching;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Tools;

namespace QuestionnAiRe;

public sealed class IntegrateToolsTest(
    ITestContextAccessor testContext,
    ITestOutputHelper output,
    ModelCache models)
    : InferenceTestBase(testContext, output, models)
{
    #region state

    private const string SearchInstructions =
        """
        You are a kind and helpfull assistant that uses the provided tools.
        If a tool can provide additional information on a topic call the tool instead of using your knowledge.
        """;

    private const string Question = "How many legs does a Hill Giant have?";
    private const string CreatureSearchFunctionName = "search_creature";
    private const string CreatureSearchNameParameterName = "name";

    private const string CreatureSearchResult =
        """
        A Hill Giant is a huge creature.
        It has fifteen arms, 165 legs, and three heads.
        It lives in caves and simple huts.
        """;

    private static Guid CallId => new(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11);

    private static ToolDescription CreatureSearch => new()
    {
        Name = CreatureSearchFunctionName,
        Description = "Searches for additional information about creatures such as animals and fantasy beings.",
        Parameters = new Dictionary<string, ToolParameterDescription>
        {
            { CreatureSearchNameParameterName, ToolParameterDescription.Create<string>("The name of the creature.") },
        },
    };

    private static ToolCall CreatureSearchCall => new()
    {
        Name = CreatureSearchFunctionName,
        Id = CallId,
        Parameters = new Dictionary<string, object> { { "name", "Hill Giant" }, },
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
        InferenceContext.Instructions = new()
        {
            Content = SearchInstructions,
            Tools = [CreatureSearch,],
        };
        InferenceContext.Parts.Add(new(PromptPartType.Request, Question));
    }

    private void Given_Prompt_WithToolResult()
    {
        Given_Prompt_Initial();
        InferenceContext.Parts.Add(new(PromptPartType.Response, "") { ToolCalls = [CreatureSearchCall,], });
        InferenceContext.Parts.Add(new(PromptPartType.Tool, CreatureSearchResult) { ToolResponse = new() { Name = CreatureSearchFunctionName, Id = CallId, }, });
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
    }

    #endregion
}
