using Microsoft.AspNetCore.Mvc;

namespace LoanDesk.Features.LoanOfficers.CreateLoanOfficer;

public static class CreateLoanOfficerEndpoint
{
    public static IEndpointRouteBuilder MapCreateLoanOfficerEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/loan-officers", async (
                [FromBody] CreateLoanOfficerRequest request,
                CreateLoanOfficerHandler handler,
                CancellationToken cancellationToken) =>
        {
            var id = await handler.HandleAsync(request, cancellationToken);
            return Results.Created($"/api/loan-officers/{id}", new { id });
        })
            .WithName("CreateLoanOfficer")
            .WithTags("LoanOfficers");

        return app;
    }
}