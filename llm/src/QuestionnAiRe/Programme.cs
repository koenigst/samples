using Microsoft.Extensions.Hosting;

namespace QuestionnAiRe;

internal static class Programme
{
    public static async Task Main(string[] args)
    {
        await CreateHostBuilder(args)
            .Build()
            .RunAsync()
            .ConfigureAwait(false);
    }

    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return new HostBuilder()
            .ConfigureDefaults(args)
            .ConfigureServices(s => s.AddApplication().BindApplication());
    }
}
