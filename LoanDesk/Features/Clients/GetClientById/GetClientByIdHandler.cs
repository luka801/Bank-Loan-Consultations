using AutoMapper;
using LoanDesk.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Features.Clients.GetClientById;

public sealed class GetClientByIdHandler(DBcontext context, IMapper mapper)
{
    public async Task<GetClientByIdResponse?> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return client is null ? null : mapper.Map<GetClientByIdResponse>(client);
    }
}