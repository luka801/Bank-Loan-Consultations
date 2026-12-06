namespace LoanDesk.Features.LoanOfficers.GetLoanOfficers;

public static class GetLoanOfficersEndpoint
{
    public static IEndpointRouteBuilder MapGetLoanOfficersEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/loan-officers", async (
                GetLoanOfficersHandler handler,
                CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(cancellationToken);
            return Results.Ok(result);
        })
            .WithName("GetLoanOfficers")
            .WithTags("LoanOfficers");

        return app;
    }
}