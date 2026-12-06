using Microsoft.AspNetCore.Mvc;

namespace LoanDesk.Features.Clients.CreateClient;

public static class CreateClientEndpoint
{
    public static IEndpointRouteBuilder MapCreateClientEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/clients", async (
                [FromBody] CreateClientRequest request,
                CreateClientHandler handler,
                CancellationToken cancellationToken) =>
        {
            var id = await handler.HandleAsync(request, cancellationToken);
            return Results.Created($"/api/clients/{id}", new { id });
        })
            .WithName("CreateClient")
            .WithTags("Clients");

        return app;
    }
}