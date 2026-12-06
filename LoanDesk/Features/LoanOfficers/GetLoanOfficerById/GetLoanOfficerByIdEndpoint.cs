namespace LoanDesk.Features.LoanOfficers.GetLoanOfficerById;


public static class GetLoanOfficerByIdEndpoint
{
    public static IEndpointRouteBuilder MapGetLoanOfficerByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/loan-officers/{id:int}", async (
                int id,
                GetLoanOfficerByIdHandler handler,
                CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
            .WithName("GetLoanOfficerById")
            .WithTags("LoanOfficers");

        return app;
    }
}