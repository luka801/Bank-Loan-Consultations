namespace LoanDesk.Features.LoanProducts.GetLoanProductById;


public static class GetLoanProductByIdEndpoint
{
    public static IEndpointRouteBuilder MapGetLoanProductByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/loan-products/{id:int}", async (
                int id,
                GetLoanProductByIdHandler handler,
                CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
            .WithName("GetLoanProductById")
            .WithTags("LoanProducts");

        return app;
    }
}