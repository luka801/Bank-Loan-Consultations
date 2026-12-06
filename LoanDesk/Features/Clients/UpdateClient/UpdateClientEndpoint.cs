using Microsoft.AspNetCore.Mvc;

namespace LoanDesk.Features.Clients.UpdateClient;


public static class UpdateClientEndpoint
{
    public static IEndpointRouteBuilder MapUpdateClientEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/clients/{id:int}", async (
                int id,
                [FromBody] UpdateClientRequest request,
                UpdateClientHandler handler,
                CancellationToken cancellationToken) =>
        {
            var updated = await handler.HandleAsync(id, request, cancellationToken);
            return updated ? Results.NoContent() : Results.NotFound();
        })
            .WithName("UpdateClient")
            .WithTags("Clients");

        return app;
    }
}