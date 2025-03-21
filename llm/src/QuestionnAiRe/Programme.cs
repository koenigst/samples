using Microsoft.Extensions.Hosting;
using QuestionnAiRe.Inference;
using QuestionnAiRe.Interaction;
using QuestionnAiRe.Stories;

namespace QuestionnAiRe;

internal static class Programme
{
    public static async Task Main(string[] args)
    {
        var hostBuilder = CreateHostBuilder(args);
        await hostBuilder.Build().RunAsync().ConfigureAwait(false);
    }

    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        var builder = new HostBuilder();
        builder.ConfigureServices(s => s.AddInteraction());
        builder.ConfigureServices(s => s.AddStories());
        builder.ConfigureServices(s => s.Configure<ModelOptions>(o => o.ModelName = "phi4_mini_instruct_unsloth_medium.gguf"));
        return builder;
    }
}
