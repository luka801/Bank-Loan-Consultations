using AutoMapper;
using LoanDesk.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Features.LoanOfficers.GetLoanOfficerById;

public sealed class GetLoanOfficerByIdHandler(DBcontext context, IMapper mapper)
{
    public async Task<GetLoanOfficerByIdResponse?> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var officer = await context.LoanOfficers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return officer is null ? null : mapper.Map<GetLoanOfficerByIdResponse>(officer);
    }
}