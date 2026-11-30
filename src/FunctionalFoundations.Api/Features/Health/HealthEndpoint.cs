namespace FunctionalFoundations.Api.Features.Health;

internal static class HealthEndpoint
{
    internal static void MapHealthEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health", () => TypedResults.Ok(new { Status = "Healthy" }));
    }
}
