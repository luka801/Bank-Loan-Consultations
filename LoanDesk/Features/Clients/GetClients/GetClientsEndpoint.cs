namespace LoanDesk.Features.Clients.GetClients;

public static class GetClientsEndpoint
{
    public static IEndpointRouteBuilder MapGetClientsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/clients", async (
                GetClientsHandler handler,
                CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(cancellationToken);
            return Results.Ok(result);
        })
            .WithName("GetClients")
            .WithTags("Clients");

        return app;
    }
}