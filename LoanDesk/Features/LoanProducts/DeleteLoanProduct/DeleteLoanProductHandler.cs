using LoanDesk.Data;

namespace LoanDesk.Features.LoanProducts.DeleteLoanProduct;

public sealed class DeleteLoanProductHandler(DBcontext context)
{
    public async Task<bool> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await context.LoanProducts.FindAsync([id], cancellationToken);
        if (product is null)
            return false;

        context.LoanProducts.Remove(product);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}