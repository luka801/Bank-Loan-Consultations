using Microsoft.AspNetCore.Mvc;

namespace LoanDesk.Features.LoanProducts.UpdateLoanProduct;

public static class UpdateLoanProductEndpoint
{
    public static IEndpointRouteBuilder MapUpdateLoanProductEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/loan-products/{id:int}", async (
                int id,
                [FromBody] UpdateLoanProductRequest request,
                UpdateLoanProductHandler handler,
                CancellationToken cancellationToken) =>
        {
            var updated = await handler.HandleAsync(id, request, cancellationToken);
            return updated ? Results.NoContent() : Results.NotFound();
        })
            .WithName("UpdateLoanProduct")
            .WithTags("LoanProducts");

        return app;
    }
}

