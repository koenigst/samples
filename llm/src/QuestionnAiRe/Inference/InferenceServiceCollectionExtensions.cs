using LLama;
using LLama.Abstractions;
using QuestionnAiRe.Syntax;

namespace QuestionnAiRe.Inference;

public static class InferenceServiceCollectionExtensions
{
    public static IServiceCollection AddInference(this IServiceCollection services)
    {
        services.AddSyntax();

        services.ConfigureOptions<ModelOptions>();

        services.TryAddTransient<LLamaProvider>();
        services.TryAddSingleton(s => s.GetRequiredService<LLamaProvider>().CreateWeights());
        services.TryAddTransient(s => s.GetRequiredService<LLamaProvider>().ContextParams);

        services.TryAddScoped<LLamaContext>();
        services.TryAddScoped<ILLamaExecutor, InteractiveExecutor>();
        services.TryAddTransient<Inferer, LlamaInferer>();

        return services;
    }
}
