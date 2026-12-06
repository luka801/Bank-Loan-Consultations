namespace LoanDesk.Features.LoanOfficers.DeleteLoanOfficer;

public static class DeleteLoanOfficerEndpoint
{
    public static IEndpointRouteBuilder MapDeleteLoanOfficerEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/loan-officers/{id:int}", async (
                int id,
                DeleteLoanOfficerHandler handler,
                CancellationToken cancellationToken) =>
        {
            var deleted = await handler.HandleAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
            .WithName("DeleteLoanOfficer")
            .WithTags("LoanOfficers");

        return app;
    }
}