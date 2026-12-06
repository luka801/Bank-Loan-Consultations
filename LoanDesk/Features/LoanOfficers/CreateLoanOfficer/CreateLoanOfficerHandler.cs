using AutoMapper;
using LoanDesk.Data;
using LoanDesk.Entities;

namespace LoanDesk.Features.LoanOfficers.CreateLoanOfficer;

public sealed class CreateLoanOfficerHandler(DBcontext context, IMapper mapper)
{
    public async Task<int> HandleAsync(CreateLoanOfficerRequest request, CancellationToken cancellationToken = default)
    {
        var officer = mapper.Map<LoanOfficer>(request);

        if (string.IsNullOrWhiteSpace(officer.EmployeeCode))
        {
            officer.EmployeeCode = $"LO-{Random.Shared.Next(1000, 9999)}";
        }

        context.LoanOfficers.Add(officer);
        await context.SaveChangesAsync(cancellationToken);

        return officer.Id;
    }
}