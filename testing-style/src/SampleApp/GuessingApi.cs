namespace SampleApp;

public sealed record GuessDto(int Value);

public static class GuessingApi
{
    private const string GuessRouteName = "guess";

    public static IEndpointRouteBuilder MapGuessingApi(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/guesses", Start);
        endpoints.MapPost("/guesses/{id:guid}", Guess).WithName(GuessRouteName);

        return endpoints;
    }

    private static IResult Start(IGuessingService service)
    {
        var id = service.Start();
        return Results.CreatedAtRoute(GuessRouteName, new { id });
    }

    private static IResult Guess(Guid id, GuessDto dto, IGuessingService service)
    {
        return service.TryGuess(id, dto.Value) is { } result
            ? Results.Ok(result)
            : Results.NotFound();
    }
}
