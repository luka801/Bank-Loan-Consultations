using AutoMapper;
using LoanDesk.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Features.LoanOfficers.GetLoanOfficers;


public sealed class GetLoanOfficersHandler(DBcontext context, IMapper mapper)
{
    public async Task<IReadOnlyList<GetLoanOfficersResponse>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var officers = await context.LoanOfficers
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return mapper.Map<IReadOnlyList<GetLoanOfficersResponse>>(officers);
    }
}