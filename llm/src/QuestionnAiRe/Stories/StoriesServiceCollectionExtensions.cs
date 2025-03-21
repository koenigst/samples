using QuestionnAiRe.Interaction;
using QuestionnAiRe.Tools;

namespace QuestionnAiRe.Stories;

public static class StoriesServiceCollectionExtensions
{
    public static IServiceCollection AddStories(this IServiceCollection services)
    {
        services.TryAddScoped<StoriesRepository>();

        services.TryAddTransient<Tool, ListStoriesTool>();
        services.TryAddTransient<Tool, StoryDetailsTool>();

        services.ConfigureTool<ListStoriesTool>();
        services.ConfigureTool<StoryDetailsTool>();

        return services;
    }
}
