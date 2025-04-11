using Microsoft.Extensions.Configuration;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Interaction;
using QuestionnAiRe.Stories;
using QuestionnAiRe.Utilities;

namespace QuestionnAiRe;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services
            .AddInteraction()
            .AddStories()
            .AddInteractionHostedServices();
    }

    public static IServiceCollection BindApplication(this IServiceCollection services)
    {
        services.AddOptions<ModelOptions>().BindConfiguration("Model").ValidateOnStart();
        services.AddOptions<AgentOptions>().Configure<IConfiguration>(Configure).ValidateOnStart();
        return services;
    }

    private static void Configure(AgentOptions options, IConfiguration configuration)
    {
        options.Instructions = configuration.GetSection("Agent:Instructions").GetMultilineString();
    }
}
