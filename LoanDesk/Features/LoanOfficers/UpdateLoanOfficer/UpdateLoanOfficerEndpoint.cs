using Microsoft.AspNetCore.Mvc;

namespace LoanDesk.Features.LoanOfficers.UpdateLoanOfficer;

public static class UpdateLoanOfficerEndpoint
{
    public static IEndpointRouteBuilder MapUpdateLoanOfficerEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/loan-officers/{id:int}", async (
                int id,
                [FromBody] UpdateLoanOfficerRequest request,
                UpdateLoanOfficerHandler handler,
                CancellationToken cancellationToken) =>
        {
            var updated = await handler.HandleAsync(id, request, cancellationToken);
            return updated ? Results.NoContent() : Results.NotFound();
        })
            .WithName("UpdateLoanOfficer")
            .WithTags("LoanOfficers");

        return app;
    }
}