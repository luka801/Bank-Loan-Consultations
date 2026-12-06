namespace LoanDesk.Features.LoanProducts.DeleteLoanProduct;

public static class DeleteLoanProductEndpoint
{
    public static IEndpointRouteBuilder MapDeleteLoanProductEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/loan-products/{id:int}", async (
                int id,
                DeleteLoanProductHandler handler,
                CancellationToken cancellationToken) =>
        {
            var deleted = await handler.HandleAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
            .WithName("DeleteLoanProduct")
            .WithTags("LoanProducts");

        return app;
    }
}