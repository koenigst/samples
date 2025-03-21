namespace QuestionnAiRe.Syntax;

public static class SyntaxServiceCollectionExtensions
{
    public static IServiceCollection AddSyntax(this IServiceCollection services)
    {
        services.TryAddTransient<PromptSyntaxProvider, PhiMiniSyntaxProvider>();

        return services;
    }
}
