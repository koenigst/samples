using LLama;
using LLama.Abstractions;

namespace QuestionnAiRe.Inference;

public static class InferenceServiceCollectionExtensions
{
    public static IServiceCollection AddInference(this IServiceCollection services)
    {
        services.ConfigureOptions<ModelOptions>();

        services.TryAddTransient<LLamaProvider>();
        services.TryAddSingleton(s => s.GetRequiredService<LLamaProvider>().CreateWeights());
        services.TryAddTransient(s => s.GetRequiredService<LLamaProvider>().ContextParams);

        services.TryAddScoped<ILLamaExecutor, StatelessExecutor>();
        services.TryAddTransient<IPromptSyntaxProvider, PhiMiniSyntaxProvider>();
        services.TryAddTransient<IInferer, LlamaInferer>();

        return services;
    }
}
