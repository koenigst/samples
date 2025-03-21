namespace QuestionnAiRe.Caching;

public sealed record ConstrainedExchange<TRequest, TValue>(
    TRequest Request,
    TaskCompletionSource<Lease<TValue>> ResponseSource);

public abstract class ConstrainedExchangeHandler<TRequest, TValue>
{
    public abstract void Handle(ConstrainedExchange<TRequest, TValue> exchange);
    public abstract void HandleTrigger();
}
