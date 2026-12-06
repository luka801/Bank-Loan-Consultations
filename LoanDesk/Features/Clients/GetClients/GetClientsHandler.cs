using AutoMapper;
using LoanDesk.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Features.Clients.GetClients;

public sealed class GetClientsHandler(DBcontext context, IMapper mapper)
{
    public async Task<IReadOnlyList<GetClientsResponse>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var clients = await context.Clients
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return mapper.Map<IReadOnlyList<GetClientsResponse>>(clients);
    }
}