using InjectedTests;
using InjectedTests.Abstractions;
using InjectedTests.Extensibility;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace QuestionnAiRe.Utilities;

public static class TestLoggerBootrapperExtensions
{
    private static readonly StaticTestLoggerAdapter StaticLoggerAdapter = new();

    static TestLoggerBootrapperExtensions()
    {
        StaticLogger.Initialize(StaticLoggerAdapter);
    }

    public static T ConfigureTestLogger<T>(this T bootstrapper, ITestOutputHelper output)
        where T : IConfigurableBootstrapper
    {
        return bootstrapper
            .ConfigureServices<T>(s => s.AddTestLogger(output))
            .ConfigureStaticTestLoggerAdapter();
    }

    public static void AddTestLogger(this IServiceCollection services, ITestOutputHelper output)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddLogging();
        services.TryAddSingleton(output);
        services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoggerProvider, TestLoggerProvider>());
    }

    private static T ConfigureStaticTestLoggerAdapter<T>(this T bootstrapper)
        where T : IConfigurableBootstrapper
    {
        var registration = new StaticTestLoggerRegistration();
        StaticLoggerAdapter.Register(registration);

        return bootstrapper
            .ConfigureServices<T>(s => s.Replace(ServiceDescriptor.Singleton(_ => registration)))
            .ConfigureInitializer(b => b.With<StaticTestLoggerRegistration, ILoggerFactory>(Initialize));
    }

    private static void Initialize(StaticTestLoggerRegistration registration, ILoggerFactory factory)
    {
        registration.Initialize(factory);
        StaticLoggerAdapter.Register(registration);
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

    private sealed class StaticTestLoggerAdapter : ILoggerFactory
    {
        private readonly AsyncLocal<StaticTestLoggerRegistration?> _registration = new();

        public void Register(StaticTestLoggerRegistration registration)
        {
            _registration.Value = registration;
        }

        public ILogger CreateLogger(string categoryName)
        {
            var factory = _registration.Value?.Factory
                ?? NullLoggerFactory.Instance;

            return factory.CreateLogger(categoryName);
        }

        public void Dispose()
        {
        }

        void ILoggerFactory.AddProvider(ILoggerProvider provider)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class StaticTestLoggerRegistration : IDisposable
    {
        private const string Disposed = "disposed";

        private object? _state;

        public ILoggerFactory? Factory => _state as ILoggerFactory;

        public void Initialize(ILoggerFactory factory)
        {
            switch (Interlocked.CompareExchange(ref _state, factory, null))
            {
                case null:
                    break;
                case Disposed:
                    throw new ObjectDisposedException(nameof(StaticTestLoggerRegistration));
                case ILoggerFactory:
                    throw new InvalidOperationException("Already initialized.");
                default:
                    throw new InvalidOperationException("Unknown state.");
            }
        }

        public void Dispose()
        {
            Interlocked.Exchange(ref _state, Disposed);
        }
    }
}
