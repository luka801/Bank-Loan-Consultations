using AutoMapper;
using LoanDesk.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Features.LoanProducts.GetLoanProductById;


public sealed class GetLoanProductByIdHandler(DBcontext context, IMapper mapper)
{
    public async Task<GetLoanProductByIdResponse?> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await context.LoanProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return product is null ? null : mapper.Map<GetLoanProductByIdResponse>(product);
    }
}