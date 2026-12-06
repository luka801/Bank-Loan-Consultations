using AutoMapper;
using LoanDesk.Data;
using LoanDesk.Entities;

namespace LoanDesk.Features.LoanProducts.CreateLoanProduct;

public sealed class CreateLoanProductHandler(DBcontext context, IMapper mapper)
{
    public async Task<int> HandleAsync(CreateLoanProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = mapper.Map<LoanProduct>(request);

        context.LoanProducts.Add(product);
        await context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}