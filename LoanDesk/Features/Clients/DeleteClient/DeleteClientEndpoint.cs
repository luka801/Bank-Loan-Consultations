namespace LoanDesk.Features.Clients.DeleteClient;


public static class DeleteClientEndpoint
{
    public static IEndpointRouteBuilder MapDeleteClientEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/clients/{id:int}", async (
                int id,
                DeleteClientHandler handler,
                CancellationToken cancellationToken) =>
        {
            var deleted = await handler.HandleAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
            .WithName("DeleteClient")
            .WithTags("Clients");

        return app;
    }
}