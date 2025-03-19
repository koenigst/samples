using InjectedTests;
using InjectedTests.Abstractions;
using Microsoft.Extensions.Logging;

namespace QuestionnAiRe.Utilities;

public static class TestLoggerBootrapperExtensions
{
    public static T ConfigureTestLogger<T>(this T bootstrapper, ITestOutputHelper output)
        where T : IConfigurableBootstrapper
    {
        return bootstrapper.ConfigureServices<T>(s => s.AddTestLogger(output));
    }

    public static void AddTestLogger(this IServiceCollection services, ITestOutputHelper output)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddLogging();
        services.TryAddSingleton(output);
        services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoggerProvider, TestLoggerProvider>());
    }

    private sealed class TestLoggerProvider(ITestOutputHelper output, TimeProvider timeProvider) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName)
        {
            return new TestLogger(this, categoryName);
        }

        public void Log(LogLevel logLevel, EventId eventId, string categoryName, string message)
        {
            output.WriteLine($"{timeProvider.GetLocalNow():s}\t{logLevel}\t{categoryName}\t{eventId}\t{message}");
        }

        public void Dispose()
        {
        }
    }

    private sealed class TestLogger(TestLoggerProvider provider, string categoryName) : ILogger
    {
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var message = formatter(state, exception);
            provider.Log(logLevel, eventId, categoryName, message);
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return null;
        }
    }
}
