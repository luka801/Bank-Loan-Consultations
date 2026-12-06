using AutoMapper;
using AutoMapper.QueryableExtensions;
using LoanDesk.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Features.LoanProducts.GetLoanProducts;

public sealed class GetLoanProductsHandler(DBcontext context, IMapper mapper)
{
    public async Task<IReadOnlyList<GetLoanProductsResponse>> HandleAsync(CancellationToken cancellationToken = default)
    {
        return await context.LoanProducts
            .AsNoTracking()
            .ProjectTo<GetLoanProductsResponse>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}