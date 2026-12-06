using Microsoft.AspNetCore.Mvc;

namespace LoanDesk.Features.LoanProducts.CreateLoanProduct;

public static class CreateLoanProductEndpoint
{
    public static IEndpointRouteBuilder MapCreateLoanProductEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/loan-products", async (
                [FromBody] CreateLoanProductRequest request,
                CreateLoanProductHandler handler,
                CancellationToken cancellationToken) =>
        {
            var id = await handler.HandleAsync(request, cancellationToken);
            return Results.Created($"/api/loan-products/{id}", new { id });
        })
            .WithName("CreateLoanProduct")
            .WithTags("LoanProducts");

        return app;
    }
}