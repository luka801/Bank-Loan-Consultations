namespace LoanDesk.Features.Clients.GetClientById;

public static class GetClientByIdEndpoint
{
    public static IEndpointRouteBuilder MapGetClientByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/clients/{id:int}", async (
                int id,
                GetClientByIdHandler handler,
                CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
            .WithName("GetClientById")
            .WithTags("Clients");

        return app;
    }
}