using AutoMapper;
using LoanDesk.Data;

namespace LoanDesk.Features.LoanProducts.UpdateLoanProduct;



public sealed class UpdateLoanProductHandler(DBcontext context, IMapper mapper)
{
    public async Task<bool> HandleAsync(int id, UpdateLoanProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await context.LoanProducts.FindAsync([id], cancellationToken);
        if (product is null)
            return false;

        mapper.Map(request, product);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}