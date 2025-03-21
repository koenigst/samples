using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace QuestionnAiRe.Utilities;

public sealed class StaticLogger : ILoggerProvider
{
    private static readonly StaticLogger Singleton = new();
    private volatile ILoggerFactory? _inner;

    private StaticLogger()
    {
    }

    public static ILoggerFactory Factory => Singleton.Inner;
    public static ILoggerProvider Provider => Singleton;

    private ILoggerFactory Inner => _inner ?? NullLoggerFactory.Instance;

    public static void Initialize(ILoggerFactory factory)
    {
        Singleton.InitializeCore(factory);
    }

    public ILogger CreateLogger(string categoryName)
    {
        return Inner.CreateLogger(categoryName);
    }

    public void Dispose()
    {
    }

    private void InitializeCore(ILoggerFactory factory)
    {
        if (Interlocked.CompareExchange(ref _inner, factory, null) is not null)
        {
            throw new InvalidOperationException("Already initialized.");
        }
    }
}
