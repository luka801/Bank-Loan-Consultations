namespace LoanDesk.Features.LoanProducts.GetLoanProducts;


public static class GetLoanProductsEndpoint
{
    public static IEndpointRouteBuilder MapGetLoanProductsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/loan-products", async (
                GetLoanProductsHandler handler,
                CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(cancellationToken);
            return Results.Ok(result);
        })
            .WithName("GetLoanProducts")
            .WithTags("LoanProducts");

        return app;
    }
}