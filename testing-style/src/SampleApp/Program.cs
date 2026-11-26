using SampleApp;

await SampleAppHost
    .CreateHostBuilder(args)
    .Build()
    .RunAsync()
    .ConfigureAwait(false);
