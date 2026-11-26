namespace SampleApp;

public static class AppServiceCollectionExtensions
{
    public static IServiceCollection AddApp(this IServiceCollection services)
    {
        services.TryAddSingleton(_ => Random.Shared);
        services.TryAddSingleton<IGuessingService, GuessingService>();

        return services;
    }
}
