using AutoMapper;
using LoanDesk.Data;

namespace LoanDesk.Features.LoanOfficers.UpdateLoanOfficer;

public sealed class UpdateLoanOfficerHandler(DBcontext context, IMapper mapper)
{
    public async Task<bool> HandleAsync(int id, UpdateLoanOfficerRequest request, CancellationToken cancellationToken = default)
    {
        var officer = await context.LoanOfficers.FindAsync([id], cancellationToken);
        if (officer is null)
            return false;

        mapper.Map(request, officer);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}