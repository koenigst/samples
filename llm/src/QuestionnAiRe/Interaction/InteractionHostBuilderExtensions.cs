using Microsoft.Extensions.Hosting;
using QuestionnAiRe.Inference;

namespace QuestionnAiRe.Interaction;

public static class InteractionHostBuilderExtensions
{
    public static IServiceCollection AddInteraction(this IServiceCollection services)
    {
        services.AddInference();

        services.TryAddSingleton<Agent>();
        services.TryAddSingleton<ConsoleChat>();

        services.AddHostedService<ConsoleChatHostedService>();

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
