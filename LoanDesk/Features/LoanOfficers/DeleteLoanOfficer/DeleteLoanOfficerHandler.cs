using LoanDesk.Data;

namespace LoanDesk.Features.LoanOfficers.DeleteLoanOfficer;


public sealed class DeleteLoanOfficerHandler(DBcontext context)
{
    public async Task<bool> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var officer = await context.LoanOfficers.FindAsync([id], cancellationToken);
        if (officer is null)
            return false;

        context.LoanOfficers.Remove(officer);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}