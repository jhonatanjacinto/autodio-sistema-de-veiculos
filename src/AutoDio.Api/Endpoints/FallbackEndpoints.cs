namespace AutoDio.Api.Endpoints;

public static class FallbackEndpoints
{
    public static IEndpointRouteBuilder MapFallbackEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", () => "Bem-vindo ao AutoDio API!").WithTags("Welcome");
        endpoints.MapFallback(() => Results.Redirect("/"));

        return endpoints;
    }
}