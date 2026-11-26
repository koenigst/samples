namespace SampleApp;

public sealed class SampleAppHost
{
    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return new HostBuilder()
            .ConfigureDefaults(args)
            .ConfigureWebHostDefaults(Configure);
    }

    private static void Configure(IWebHostBuilder builder)
    {
        builder
            .ConfigureServices(s => s.AddApp())
            .Configure(Configure);
    }

    private static void Configure(IApplicationBuilder builder)
    {
        builder
            .UseRouting()
            .UseEndpoints(Configure);
    }

    private static void Configure(IEndpointRouteBuilder builder)
    {
        builder.MapGuessingApi();
    }
}
