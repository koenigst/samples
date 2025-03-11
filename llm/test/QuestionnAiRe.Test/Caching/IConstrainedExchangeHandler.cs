namespace QuestionnAiRe.Caching;

public sealed record ConstrainedExchange<TRequest, TValue>(
    TRequest Request,
    TaskCompletionSource<Lease<TValue>> ResponseSource);

public interface IConstrainedExchangeHandler<TRequest, TValue>
{
    void Handle(ConstrainedExchange<TRequest, TValue> exchange);
    void HandleTrigger();
}
