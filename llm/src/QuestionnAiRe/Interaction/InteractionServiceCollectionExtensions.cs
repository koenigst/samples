using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Tools;

namespace QuestionnAiRe.Interaction;

public static class InteractionServiceCollectionExtensions
{
    public static IServiceCollection AddInteraction(this IServiceCollection services)
    {
        services.AddInference();

        services.TryAddSingleton<Agent>();
        services.TryAddSingleton<ConsoleChat>();

        services.ConfigureOptions<AgentOptions>();
        services.TryAddSingleton<IValidateOptions<AgentOptions>, AgentOptionsValidator>();

        return services;
    }

    public static IServiceCollection AddInteractionHostedServices(this IServiceCollection services)
    {
        return services.AddHostedService<ConsoleChatHostedService>();
    }

    public static IServiceCollection ConfigureTool<T>(this IServiceCollection services)
        where T : Tool, IDescribedTool
    {
        services.Configure<AgentOptions>(o => o.Tools.Add(new(T.Description, typeof(T))));

        return services;
    }

    private sealed class ConsoleChatHostedService(ConsoleChat chat) : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return chat.RunAsync(stoppingToken);
        }
    }
}
